# Known issues and observations

## 1. Creating a new smart collection with zero matches

**Reproduced:** Creating a new smart collection whose Genre rule deliberately matched no media failed with `System.NullReferenceException` inside `CollectionService.CreateNewCollectionAsync()`.

A similar error occurred when a Favourite Actors collection initially had no matching items. A collection with matching members was subsequently created successfully.

**Unconfirmed cause:** A null return from Emby's collection-creation API with an empty `ItemIdList` is one hypothesis, not a proven diagnosis. The stack trace identifies the method but not the precise null expression.

This was reproduced with an unrelated Genre rule, so it is not specific to Favourite Actors. However, it has **not** been independently reproduced using the untouched original DLL. Do not label it definitively as an upstream defect.

## 2. Empty collection visibility

An existing collection with members updated successfully to zero after its last matching item was removed. Its SmartLists definition remained available, but the empty collection disappeared from ordinary Emby collection browsing. When a match returned, the collection reappeared.

The behaviour was also observed using an unrelated Genre rule. Setting `Min Items` to **0** or leaving it blank did not keep the empty collection visible.

The inspected SmartLists code only enters its deliberate below-minimum deletion branch when `MinItems.GetValueOrDefault() > 0`; therefore this specific branch does not explain the observation. Whether Emby hides an empty BoxSet or removes it internally remains unverified.

## 3. Existing filtering performance

The progress counter represented 7,270 Movie candidates from the wider media pool, rather than only the selected library. This behaviour was accepted and deliberately not changed as part of the Favourite Actors extension.

## Privacy

No private Emby logs, API tokens, internal addresses, real performer names, personal list names or user-specific library paths should be included in a public submission. Logs shared during development contained an API token and should be redacted before any external use; credential rotation is recommended.
