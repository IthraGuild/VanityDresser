# Changelog

## 0.3.0

### EasySettings
- Added EasySettings integration for `DefaultWardrobe`, `WardrobeFirst`, and `DefaultWardrobeIsCharacterSlot`.
### Commands
- Removed `/vd wardrobefirst`, `/vd defaultwardrobe`, `/wardrobeischarslot`, and `/vd currentwardrobe` in favor of EasySettings integration.
- Fixed inconsistent case-sensitivity by rewriting deserialization code.
### Config
- Renamed config file from `VanityDresserMod` to `VanityDresser`, which is technically a breaking change.

## 0.2.0

### WARNING
- JSON serialization has changed. Your old save data will not work unless manually updated to include the new data.
### Quality of Life
- Prettified chat messages.
- Added error handling & logging.
- Added aliases for all commands. Each command has a 3 letter shorthand alias, in addition to synonyms.
### Wardrobes
- Added wardrobe field. Wardrobes act as folders for your outfits. By default, each character gets their own wardrobe.
### Commands
- Updated `/vd save`, `/vd load`, `/vd delete`, `/vd list` to optionally take a wardrobe argument.
- Added `/vd listall`, `/vd reload`, `/vd wardrobefirst`, `/vd defaultwardrobe`, `/wardrobeischarslot`, and `/vd currentwardrobe` commands. See ReadMe for details.
- Commands are now case-insensitive. Old save data, if manually updated to work, might still be case-sensitive.
### Config
- Added `DefaultWardrobe`, `WardrobeFirst`, and `DefaultWardrobeIsCharacterSlot` config settings. See config file for details.

## 0.1.0

- Initial public prototype.