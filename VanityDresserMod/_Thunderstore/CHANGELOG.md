<!--suppress SpellCheckingInspection -->
# Changelog

## 0.5.1
- Added `null` check to shield loading logic, making it consistent with other slots.

## 0.5.0

### Quality of Life
- If a vanity slot is hidden at time of saving the outfit, loading said outfit will clear that slot instead of leaving it as-is.
### EasySettings
- Added `Invert Empty/Hidden Slot Behavior` toggle, so empty slots mean clear while hidden slots mean leave as-is. Changing this toggle only affects how outfits are saved, not how they're loaded.

## 0.4.1

### Quality of Life
- Icon updated with one drawn by WeafyAnna.
### Commands
- Added `/vd rename` and `/vd renameWardrobe` commands. See ReadMe for details.
- Removed `catalogue` alias from `/vd list` and `/vd listwardrobe`. Too long.
- Fixed a bug in `/vd list` where it would use the wardrobe spelling from what you typed into the command instead of what was stored.

## 0.4.0

### Quality of Life
- Chat messages now use the stored names instead of what you typed into the command.
- Wardrobe names are now wrapped in brackets (`[wardrobe]`), with a slightly different color from other text to stand out.
- Color codes used in rich text have been shortened.
- Saving data to file has been made async.
### EasySettings
- Changed formatting of EasySettings section header to resemble those of other mods.
- Replaced `Override Default with Current Character Slot` toggle with `Override Default with Character...` dropdown, featuring options for `Slot` and `Name`.
### Commands
- Added `/vd update` and `/vd listWardrobe` commands. See ReadMe for details.
- `/vd list` and `/vd load` now support nearest match. Kicks in for queries of 3 characters or longer.
- Added additional aliases for `/vd save`, `/vd load`, and `/vd reload`.
### Config
- Replaced `DefaultWardrobeIsCharacterSlot` with `DefaultWardrobeOverride`. Default behavior is still to override default with slot number.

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