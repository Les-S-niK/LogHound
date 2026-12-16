feat(cli): Add `--format json|text` CLI option
fix(detector): Add statuses amount verification in `ScanDetector`
feat(detector) Add `IDetector` interface, implement `ScanDetector`
refactor(cli): Minor changes. Update usage, remove unnecessary usings
feat(cli): Add `--report <path>` to export findings to CSV
tests(generator): Add tests for the Generator
feat(cli): Add CLI parameters and detector output
refactor(generator): split log generator into smaller methods
feat(generator): Add and implement log generator
chore(readme): Update `README.md`
format(tests): Format `DetectorTests` document
refactor(detector): Simplify detector code to make it easier to read
refactor(detector): Move threshold check to the beginning of the loop
fix(detector): Throw exception in `FailedRequestDetector` when set is empty
tests(detector): Add tests for `FailedRequestDetector`
feat(detector): Implement `FailedRequestDetector`
feat(detector): Change namespaces for `Finding` and Detector
fix(detector): Remove static modifier in `FailedRequestDetector`.
feat(detector): Make `FailedRequestDetector` static class
feat(detector): Add new classes that will be used to detect suspicious traffic
feat(cli): implement CLI log file processing and statistics
refactor(core): Refactor `Parse` public method in `LogParser`
feat(parser): Implement `LogParser.Parse` method
tests(parser): add tests for `LogParser` class
feat(parser): Change `TryParse` signature. Format files
feat(parser): `LogEntry` and `LogParser` declarations
chore(readme): Update `README.md`
