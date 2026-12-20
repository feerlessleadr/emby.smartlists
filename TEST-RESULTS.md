# Test results and verification

## Automated

Locally reported Release build and test run of the cleaned contribution copy, using Emby server assemblies:

- **1,885 tests passed**
- **0 failed; 0 skipped**
- Test execution: approximately **4.3 seconds**
- Existing xUnit warning `xUnit1025` about duplicate `InlineData` in `AutoRefreshParentFavoriteTests` appeared, along with a duplicate test-ID warning.

These tests do not by themselves prove live Emby event routing.

## Live functional verification

On a local Emby installation, a test actor had **53 credited media appearances**:

| Test | Observed result |
| --- | --- |
| Favourite Actors playlist manual refresh | 53 matching entries |
| Favourite Actors collection creation with matching items | 53 matching entries |
| Unfavourite the test Person | Automatic update, 53 → 0 in playlist and collection |
| Favourite the Person again | Automatic update, 0 → 53 in both formats |
| Restart Emby with 53 matches | Both formats retained 53 entries |

An automatic playlist refresh completed successfully in approximately **28 seconds**. The underlying Movie candidate pool contained **7,270 items** before library-specific filtering. This existing filtering strategy was intentionally left unchanged.

## Verification still recommended

- Repeat on a clean server profile and different users/libraries.
- Add end-to-end automated tests for Person favourite events and collection/playlist routing.
- Verify the maintainer's supported Emby server versions and build environment.
- Review zero-match collection creation separately; see `KNOWN-ISSUES.md`.
