# Favourite Actors rule for Emby SmartLists

## Purpose

This contribution proposes a per-user **Favourite Actors** Boolean rule for SmartLists. It matches media items credited with at least one actor favourited by the selected Emby user, for use in both smart playlists and smart collections.

## Behaviour

- Select **People → Favourite Actors**, **Equals / Not Equals**, and **Yes / No**.
- Evaluate actor favourites for the selected user, retaining the existing default-user behaviour.
- Resolve credited actor names to Emby Person records and cache lookups during refresh. The internal credit `PersonInfo.Id` was observed as zero and `ItemId` referred to the associated media item, so neither could be used as the Person identifier.
- Automatically refresh affected lists when a Person is favourited or unfavourited, for playlists and collections.
- Preserve the original plugin's broader candidate selection, sorting and other filtering behaviour.

## Review and integration

This is a proposed extension to the original SmartLists v0.1.14 source, tested as a locally versioned build (0.19.17). It is **not** an official release. The author is welcome to review, adapt or decline any changes.

The package contains two projects: `Emby.Plugin.SmartLists` and `Emby.Plugin.SmartLists.Tests`. Build dependencies include the compatible Emby server assemblies. See `CHANGES.md`, `TEST-RESULTS.md` and `KNOWN-ISSUES.md` before integration.

## Scope

The original media-pool filtering behaviour has deliberately not been optimised. Empty-collection behaviour is documented separately and is not claimed to be fixed by this contribution.
