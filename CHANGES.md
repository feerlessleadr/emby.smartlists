# Changed-file inventory

Compared with the unmodified v0.1.14 project, nine plugin source files differ:

| File | Purpose of proposed change |
| --- | --- |
| `Configuration/config-core.js` | Boolean/user-data field classification and People field mapping. |
| `Configuration/config-rules.js` | Correct People subfield change handling, operators, values and user selector. |
| `Core/SmartList.cs` | Favourite Actors extraction requirements and rule integration. |
| `Core/QueryEngine/Expression.cs` | Rule expression support. |
| `Core/QueryEngine/Factory.cs` | Actor name-to-Person resolution, cached lookups and per-user favourite evaluation. |
| `Core/QueryEngine/FieldRegistry.cs` | Register the Favourite Actors field. |
| `Core/QueryEngine/Operand.cs` | Store per-user Favourite Actors values. |
| `Services/Shared/AutoRefreshService.cs` | Person favourite-change routing for playlists and collections, cached and fallback paths. |
| `Services/Shared/RefreshQueueService.cs` | Related refresh/cache support. |

Two test files were added:

- `Core/QueryEngine/FavoriteActorsTests.cs`
- `Services/Shared/AutoRefreshFavoriteActorsTests.cs`

This is a file inventory, not a line-by-line review. The maintainer should inspect the source diff and confirm each modification fits the upstream architecture. The second test file currently focuses on rule recognition, not full event-to-refresh integration.
