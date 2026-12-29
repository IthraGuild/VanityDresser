# Changelog

## 1.1.0

### Quality of Life
- HB dye slot default behavior now matches saveDye's value.
- Rewrote HB dye slot optimization to only skip slots that match the main dye.
- Rewrote dye application code to account for modded dye desync bug.
- Loading an outfit now triggers a character save.
- Nearest match now calculates Levenshtein distance as a backup method; typos can produce results now.
- Formatting tweaks to ReadMe.
- Revised wording for nearest match and dye argument explanations.
- Fixed missing link to Tanuki Atlyss.
- Removed a redundant error message regarding Homebrewery version compatability.
- Refactored HB upgrade script conditionals.
### EasySettings
- Moved settings to a dedicated tab.
- Added options for Race and Class names to `Override Default with Character...` and re-ordered options to be alphabetical, bar `None` which stays at the top.
- Added `Nearest Match Length` setting, which determines the minimum string length to perform nearest matches on.
- Added `Secondary Match Distance` setting, which determines the maximum Levenshtein distance for the secondary nearest match method.
### Commands
- `/vd list` now takes an optional outfit argument, showing nearest match results when provided.
- `/vd listALl` now takes an optional outfit argument, showing nearest match results when provided.
- `/vd listWardrobe` now takes an optional wardrobe argument, showing nearest match results when provided.
- Added `rmv` alias to `/vd delete`.
- Added `search` alias to `/vd list`.
- Added `searchAll` alias to `/vd listAll`.
- Added `searchWdr`, `searchWardrobe`, `searchWardrobes` aliases to `/vd listWardrobe`.
### Config
- Added `SaveOnLoad` setting to disable new auto-save feature.

## 1.0.2

### Commands
- `/vd rename` can once again recapitalize names.

## 1.0.1

### Quality of Life
- Updated repo link to point to main branch.
- Clarified syntax behavior for optional dye arguments.
- Reordered list of command names in Save Data section to reflect ordering elsewhere.
### Commands
- `/vd rename` now properly checks for name collision before removing the old entry. Used to just delete the old entry if the new entry already existed, instead of aborting.

## 1.0.0

- Initial Thunderstore release.

<details><summary><b>Prototype</b></summary>

## 0.6.2

### Quality of Life
- Prettified ReadMe with help from ZeinaKC.
- Made terminology consistent throughout code and ReadMe.
### Config
- Renamed and resorted categories to match ReadMe and EasySettings sorting.

## 0.6.1

### Quality of Life
- Optimized dye serialization to omit HB dye info when redundant.
- ZeinaKC helped with the ReadMe again.
### EasySettings
- Settings have been reordered. Default wardrobe related settings are at the top, followed by behavior altering, then cosmetic.
- `Toggle Wardrobe First Syntax` is now hidden while `Always Use Default Wardrobe` is enabled. Updates on Apply.
- Added `Homebrewery Dye HBit Field Order` dropdown. Lets you decide which bit corresponds to which gear slot.
- Added more colors (Aquamarine, Pink, ReaperRed, Redbrewery, RossoCorsa, SeaGreen, Turquoise, WeafyGreen) to `Color of Outfit Names` and `Color of Wardrobe Names`.
### Commands
- HBit field argument for HB dye slots now accepts `x`/`X` in addition to `1` and `0`. `x`/`X` means to undye the slot on load.
### Config
- Added `JsonFormatting` setting. Can reduce file size at the cost of readability.

## 0.6.0

### Quality of Life
- Dye information is now saved with outfits. Soft dependency for Homebrewery added, to save its per slot dyes.
- Updated ReadMe formatting with help of ZeinaKC.
- Redid text highlighting of chat messages. Yellow is now the default color, with cyan for key information, and red for errors.
- Laid groundwork for upgrade to Homebrewery V5. Existing outfits should work as expected on V5, though the new HB dye slot feature will become disabled until a proper patch is made.
### EasySettings
- Added `Always Use Default Wardrobe` toggle, does what it says on the tin.
- Added `Color of Outfit Names` and `Color of Wardrobe Names` dropdowns, letting you customize what color they appear as in chat.
### Commands
- Added bit flag and bit field optional arguments to `/vd save` and `/vd update`, allowing manual control of saved dye information. See ReadMe for details.
- Added `move` alias to `/vd rename`.
- Updated `/vd rename` help message to use `outfitFrom`/`To` and `wardrobeFrom`/`To` to aid understanding.
- Changed print format of `/vd listall` to be as if you had called `/vd list` on every wardrobe.
### Config
- Added `HomebreweryVersion` string to track HB version. Used to run the upgrade script automatically.

## 0.5.1

### Quality of Life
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
</details>