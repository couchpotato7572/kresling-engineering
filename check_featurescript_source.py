"""Conservative source checks; this is not an Onshape FeatureScript compiler."""
from collections import Counter
from pathlib import Path
import re


def check_precondition_order(precondition):
    """Check visibility dependencies in this source's explicit UI declarations.

    Group braces preserve available parameters; conditional branches do not.
    This is a source guard for our UI subset, not a FeatureScript type checker.
    """
    clean = re.sub(r'//[^\n]*|"(?:\\.|[^"\\])*"', '', precondition)
    tokens = re.findall(r'[A-Za-z_]\w*|\S', clean)

    def closing(i, left, right):
        depth = 1
        j = i + 1
        while depth:
            assert j < len(tokens), 'Unclosed UI expression'
            depth += (tokens[j] == left) - (tokens[j] == right)
            j += 1
        return j

    def statement(i, available):
        token = tokens[i]
        if token == 'annotation':
            return closing(i + 1, '{', '}')
        if token == 'if':
            end = closing(i + 1, '(', ')')
            condition = tokens[i + 2:end - 1]
            for j in range(len(condition) - 2):
                if condition[j:j + 2] == ['definition', '.']:
                    name = condition[j + 2]
                    assert name in available, f'UI comparison uses parameter {name} before an unconditional declaration in this scope'
            end = statement(end, available.copy())
            if end < len(tokens) and tokens[end] == 'else':
                end = statement(end + 1, available.copy())
            return end
        if token == '{':
            i += 1
            while i < len(tokens) and tokens[i] != '}':
                i = statement(i, available)
            return i + 1
        if tokens[i:i + 2] == ['definition', '.'] and tokens[i + 3:i + 4] == ['is']:
            available.add(tokens[i + 2])
        if re.fullmatch(r'is(?:Length|Angle|Integer|Real)', token):
            end = closing(i + 1, '(', ')')
            if tokens[i + 2:i + 4] == ['definition', '.']:
                available.add(tokens[i + 4])
            return end
        return i + 1

    available = set()
    i = 0
    while i < len(tokens):
        i = statement(i, available)


def check_crease_gap_source(source):
    """Keep the executable crease-setback calculation present and in order."""
    block = source.split('const ridge = dot(other.n, uB)', 1)[1].split('cr.outer =', 1)[0]
    statements = [
        'var gA = halfGap;', 'var gB = halfGap;', 'if (ridge)',
        'const shift = kOffset(other.n, face.n, other.t, face.t);',
        'gA = max(gA, dot(shift, uA) + clearance / 2);',
        'gB = max(gB, dot(shift, uB) + clearance / 2);',
        'gaps[cr.a][cr.ia] = gA;', 'gaps[f][e] = gB;',
    ]
    previous = -1
    for statement in statements:
        current = block.find(statement)
        assert current > previous, f'Missing or reordered crease-setback statement: {statement}'
        previous = current


def check(path=Path(__file__).with_name('kreslingEngineering.fs')):
    source = path.read_text()
    assert source.startswith('FeatureScript 2144;\nimport(path : "onshape/std/common.fs", version : "2144.0");\nimport(path : "onshape/std/chamfertype.gen.fs", version : "2144.0");\n'), 'Missing or mismatched pinned standard-library imports'
    assert len(re.findall(r'^FeatureScript\s+\d+;', source, re.M)) == 1
    assert len(re.findall(r'^import\(', source, re.M)) == 2
    precondition = source.split('precondition\n{', 1)[1].split('\n}\n{', 1)[0]
    check_precondition_order(precondition)
    check_crease_gap_source(source)
    scalar = re.findall(r'\bis(?:Length|Angle|Integer|Real)\s*\(\s*\w+\.(\w+)\s*,', precondition)
    typed = re.findall(r'\b\w+\.(\w+)\s+is\s+\w+\s*;', precondition)
    duplicates = [name for name, count in Counter(scalar + typed).items() if count > 1]
    assert not duplicates, f'Duplicate feature parameter IDs: {duplicates}'
    scrubbed = re.sub(r'//[^\n]*|"(?:\\.|[^"\\])*"', '', source)
    assert not re.search(r'\b(?:const|var)\s+box\b', scrubbed), 'Reserved keyword box used as a variable name'
    assert not re.search(r'\.\s*(?:type|function|enum|import|export|const|var|if|else|for|return)\b', scrubbed), 'Reserved keyword after dot'
    stack = []
    pairs = {')': '(', ']': '[', '}': '{'}
    for token in scrubbed:
        if token in '([{':
            stack.append(token)
        elif token in ')]}':
            assert stack and stack.pop() == pairs[token], 'Unbalanced source delimiters'
    assert not stack
    definitions = set(re.findall(r'function\s+(k\w+)\(', source))
    calls = set(re.findall(r'\b(k[A-Z]\w*)\s*\(', source))
    assert calls <= definitions, f'Missing helper functions: {calls - definitions}'
    assert '"keepTools" : keepTools' in source
    assert 'id + "reserveTPU"' in source
    assert 'MODIFIER_ONLY_NOT_PRINT__crease_' in source
    assert 'definition = mergeMaps(K_MANUFACTURING_DEFAULTS, definition)' in source
    assert 'definition.tpuEnabled is boolean;' in precondition
    assert 'definition.modifierEnabled is boolean;' in precondition
    assert source.count('BooleanOperationType.SUBTRACTION') == 1, 'Subtraction bypasses the disjoint-query guard'
    for helper in ('kBatchCut', 'kCircleCut'):
        body = source.split('function ' + helper + '(', 1)[1].split('\nfunction ', 1)[0]
        capture = body.find('kSolidSnapshot(context, target)')
        creation = body.find('newSketchOnPlane' if helper == 'kCircleCut' else 'kCircleBatch')
        assert 0 <= capture < creation, 'Targets must be captured before tool creation'
    assert 'qIntersection([targetBodies, toolBodies])' in source
    assert 'row.cellTwist' in source and 'hit["type"]' in source
    print(f'Source checks passed: {len(scalar + typed)} unique parameter IDs, {len(definitions)} complete helpers. Onshape compilation is still required.')


if __name__ == '__main__':
    check()
