"""Regressions for compiler errors that independent mesh tests cannot catch."""
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

from check_featurescript_source import check, check_precondition_order, check_crease_gap_source


class SourceRegressionTests(unittest.TestCase):
    def test_prior_selector_is_available(self):
        check_precondition_order('''
            definition.mode is Mode;
            if (definition.mode == Mode.CUSTOM) {
                isLength(definition.length, LENGTH_BOUNDS);
            }
        ''')

    def test_forward_selector_is_rejected(self):
        with self.assertRaisesRegex(AssertionError, 'mode'):
            check_precondition_order('''
                if (definition.mode == Mode.CUSTOM) {}
                definition.mode is Mode;
            ''')

    def test_conditional_selector_cannot_escape_its_branch(self):
        with self.assertRaisesRegex(AssertionError, 'connection'):
            check_precondition_order('''
                definition.modular is boolean;
                if (definition.modular) {
                    definition.connection is Connection;
                }
                if (definition.modular && definition.connection == Connection.PIN) {}
            ''')

    def test_nested_selector_is_available_within_its_branch(self):
        check_precondition_order('''
            definition.modular is boolean;
            if (definition.modular) {
                definition.connection is Connection;
                if (definition.connection == Connection.PIN) {}
            }
        ''')

    def test_unconditional_annotation_group_preserves_order(self):
        check_precondition_order('''
            annotation { "Group Name" : "Connections" } {
                definition.connection is Connection;
            }
            if (definition.connection != Connection.OPEN) {}
        ''')

    def test_missing_crease_initializer_is_rejected(self):
        source = Path(__file__).with_name('kreslingEngineering.fs').read_text()
        check_crease_gap_source(source)
        for name in ('gA', 'gB'):
            with self.subTest(name=name), self.assertRaisesRegex(AssertionError, 'Missing'):
                check_crease_gap_source(source.replace(f'var {name} = halfGap;', ''))

    def test_missing_convex_clearance_is_rejected(self):
        source = Path(__file__).with_name('kreslingEngineering.fs').read_text()
        with self.assertRaisesRegex(AssertionError, 'Missing'):
            check_crease_gap_source(source.replace('gA = max(gA, dot(shift, uA) + clearance / 2);', ''))

    def test_late_or_missing_target_capture_is_rejected(self):
        source = Path(__file__).with_name('kreslingEngineering.fs').read_text()
        with TemporaryDirectory() as directory:
            path = Path(directory) / 'broken.fs'
            path.write_text(source.replace('const targets = kSolidSnapshot(context, target);', 'const targets = target;'))
            with self.assertRaisesRegex(AssertionError, 'before tool creation'):
                check(path)

    def test_subtraction_bypassing_guard_is_rejected(self):
        source = Path(__file__).with_name('kreslingEngineering.fs').read_text()
        with TemporaryDirectory() as directory:
            path = Path(directory) / 'broken.fs'
            path.write_text(source + '\nfunction kBypass(context is Context, id is Id) { opBoolean(context, id, {"operationType" : BooleanOperationType.SUBTRACTION}); }\n')
            with self.assertRaisesRegex(AssertionError, 'bypasses'):
                check(path)


if __name__ == '__main__':
    unittest.main(verbosity=2)
