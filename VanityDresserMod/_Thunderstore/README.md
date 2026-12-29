# Vanity Dresser
#### Create and manage vanity outfits.

---
## Notable Behavior
<details open><summary></summary>

#### General
- Once an outfit is saved, the respective items are no longer required to load said outfit. Not even Illusion Stones!

<!-- -->
- Items in an outfit are saved by internal names, so changes to item names may break outfits!

- When loading an outfit, unfound items leave their respective slots as-is.

<!-- -->
- Loading an outfit triggers a character save. This can be disabled in the config file (`Misc > SaveOnLoad`).

#### Naming
- Names can contain any character you can enter into the chat box. Of note, double quotations (`""`) are used by CommandLib to group contents into a single argument (otherwise whitespace separated), so you can't pass them into an argument.

- Outfits within the same wardrobe cannot share a name. Commands will fail if you try to do so.\
  Wardrobes are like folders for your outfits.

#### Optional Arguments
- Outfits save the currently equipped dye *(including HB slot dyes, if available)*. This behavior can be overriden with optional arguments `"optional:saveDye(bitFlag)"` (`0` - `1`) and `"optional:saveHBDye(hbitField)"` (`0000` - `1111`) on commands that support them.

<!-- -->
- When `"optional:wardrobe"` is not provided to a command, `Default Wardrobe` from the settings is implicitly provided instead.

- When `"optional:saveDye(bitFlag)"` is not provided to a command, `1` is implicitly provided.

- When `"optional:saveHBDye(hbitField)"` is not provided to a command, its hbits are implicitly set to match saveDye (`0000` or `1111`). Each hbit corresponds to a different HB slot dye: *(left-to-right)* Helm, Chest, Leggings, Cape. This order can be changed with `Homebrewery Dye HBit Field Order` in the settings. HBits support values of `0`, `1`, and `x`/`X`.

<!-- -->
- `"optional:saveDye(bitFlag)"` and `"optional:saveHBDye(hbitField)"` can be provided in either order, due to their signatures being unique.

#### Defaults
- By default, `Default Wardrobe` is overriden to be your current character's slot number, effectively creating character specific wardrobes. All wardrobes are accessible to all characters via `"optional:wardrobe"` arguments, except when `Always Use Default Wardrobe` is enabled in the settings.

- By default, empty vanity slots will not be loaded *(leaves slot unchanged)*, while hidden vanity slots will clear their respective slot on load *(removes the illusion)*. `Invert Empty/Hidden Slot Behavior` in the settings changes this behavior.\
  Note: The slot *behavior* is saved to outfits, *not* empty/hidden state; the toggle only affects how outfits are *saved*, *not* how they're loaded.

- By default, nearest match is performed on arguments of 3 characters or longer in commands that support it. This value can be adjusted with the setting `Nearest Match Length`. If the primary method of nearest match turns up nothing, a secondary method using the Levenshtein distance calculated between strings is used instead. By default, the cutoff is a distance of 2 or less. This can be adjusted with the `Secondary Match Distance` setting.

#### Text Coloration
- Chat messages are in yellow, with cyan highlighting for key information, and red for errors. Additional information is logged to the BepInEx console.

- By default, outfit and wardrobe names are displayed in cyan. This can be changed with `Color of Outfit Names` and `Color of Wardrobe Names` in the settings.

#### Desync
- Due to how modded dyes are handled between vanilla & Homebrewery, used dyes can produce the right color but equip the wrong item (see equipped dye icon). Care has been taken to mitigate this bug, but an outfit's main dye can still be saved incorrectly if done in multiplayer as a client; this can cause unexpected colors when loading an outfit with undye properties or explicitly no saved HB slot dyes.
</details>

---
## Chat Commands
<details><summary></summary>

### Root Command 
- `/vd` - `/vanitydresser`

#### Saving
- `/vd save "outfit" "optional:wardrobe" "optional:saveDye(bitFlag)" "optional:saveHBDye(hbitField)"`\
  Saves your current vanity slots and dye as "outfit" in "wardrobe". Will create "wardrobe" automatically.
  - "saveDye" can be `0` *(don't save equipped dye)* or `1` *(save equipped dye)*. 
  - "saveHBDye" is 4 hbits, each corresponding to a different HB slot dye: *(left-to-right)* Helm, Chest, Leggings, Cape. HBits can be `0` *(don't save the slot dye)*, `1` *(save the slot dye)*, or `x`/`X` *(save the slot as undye)*.
  - "wardrobe" must be specified first for "saveDye" or "saveHBDye" to become accessible.
  
  ***Aliases:*** `sav`, `register`, `tag`, `add`.

#### Loading
- `/vd load "outfit" "optional:wardrobe"`\
  Applies a saved outfit to your vanity slots and dye, items not required. "outfit" and "wardrobe" can be nearest matched, respectively.\
  ***Aliases:*** `lod`, `equip`, `wear`, `use`.

#### Deleting
- `/vd delete "outfit" "optional:wardrobe"`\
  Removes the named outfit from save data.\
  ***Aliases:*** `del`, `rmv`, `remove`, `burn`.

#### Modifying
- `/vd update "outfit" "optional:wardrobe" "optional:saveDye(bitFlag)" "optional:saveHBDye(hbitField)"`\
  Saves your current vanity slots and dye to an existing outfit, overwriting its current contents.\
  ***Aliases:*** `upd`, `overwrite`, `rewrite`, `redo`.

<!-- -->
- `/vd rename "outfitFrom" "optional:wardrobeFrom" "outfitTo" "optional:wardrobeTo"`\
  Renames "outfitFrom" to "outfitTo".
  - *At 3 arguments:* "outfitFrom" in "wardrobeFrom" is renamed to "outfitTo". 
  - *At 4 arguments:* "outfitFrom" in "wardrobeFrom" is renamed to "outfitTo" and moved to "wardrobeTo".

  ***Aliases:*** `rnm`, `move`.

<!-- -->
- `/vd renameWardrobe "wardrobeFrom" "wardrobeTo"`\
  Renames "wardrobeFrom" to "wardrobeTo".
  - If "wardrobeTo" exists, "wardrobeFrom" is merged into "wardrobeTo" and "wardrobeTo"'s name is updated.

  ***Aliases:*** `rnw`, `renameWdr`, `migrate`, `merge`.

#### Browsing
- `/vd list "optional:wardrobe" "optional:outfit"`\
  Lists all saved outfits within a given wardrobe, comma separated. "wardrobe" can be nearest matched. 
  - Providing "outfit" in addition to "wardrobe" shows results for nearest match.
    
  ***Aliases:*** `lst`, `browse`, `search`.

<!-- -->
- `/vd listAll "optional:outfit"`\
  Lists all saved outfits by wardrobe, as if you called `/vd list` for every wardrobe.
  - Providing "outfit" shows results for nearest match.

  ***Aliases:*** `lsa`, `browseAll`, `searchAll`.

<!-- -->
- `/vd listWardrobe "optional:wardrobe"`\
  Lists all wardrobes in save data, comma separated. 
  - Providing "wardrobe" shows results for nearest match. Ignores `Default Wardrobe`.
    
  ***Aliases:*** `lsw`, `listWdr`, `listWardrobes`, `browseWdr`, `browseWardrobe`, `browseWardrobes`, `searchWdr`, `searchWardrobe`, `searchWardrobes`.

#### Refreshing
- `/vd reload`\
  Reloads outfits from the JSON file used to save data. Only useful if you want to manually edit the data. Will fall back to already cached data if a parsing error occurs.\
  ***Aliases:*** `rld`, `initialize`, `init`, `refresh`.
</details>

---
## EasySettings
<details><summary></summary>

#### Default Wardrobe
- `Default Wardrobe` *(TextField)*\
  When `"optional:wardrobe"` is not provided to a chat command, this string is used instead.

- `Override Default with Character...` *(Dropdown)*\
  Overrides `Default Wardrobe` to be certain data from your current character, effectively creating character specific wardrobes.\
  ***Options:*** `None` *(disable override)*, `Class`, `Name`, `Race`, `Slot`.

- `Always Use Default Wardrobe` *(Toggle)*\
  Removes `"optional:wardrobe"` from all commands, forcing the use of `Default Wardrobe`.

#### Behavior Options
- `Toggle Wardrobe First Syntax` *(Toggle)*\
  Switches around the chat command syntax from `"outfit" "optional:wardrobe"` to `"optional:wardrobe" "outfit"` while enabled.
  - This setting is hidden while `Always Use Default Wardrobe` is active.

- `Invert Empty/Hidden Slot Behavior` *(Toggle)*\
  Swaps the behavior of empty and hidden vanity slots when saving outfits. \
  While enabled, empty slots will clear the slot on load while hidden slots will leave it as-is. 
  Only affects how outfits are saved, not how they're loaded; this toggle has no effect on existing outfit behavior.

<!-- -->
- `Nearest Match Length` *(AdvancedSlider)*\
  Sets the minimum length needed for nearest match to be performed. Strings below this length are only tested for exact matches.\
  ***Range:*** 1 - 10

- `Secondary Match Distance` *(AdvancedSlider)*\
  Sets the maximum Levenshtein distance allowed for the secondary nearest match method. Strings further than this value from the string to match are not considered.\
  ***Range:*** 1 - 10

<!-- -->
- `Homebrewery Dye HBit Field Order` *(Dropdown)*\
  Changes which slot each hbit corresponds to for `"optional:saveHBDye(hbitField)"`. 
  - This setting is hidden when a supported version of Homebrewery is not detected.

  ***Options:*** `HeCpChLg`, `HeChCpLg`, `HeChLgCp`.\
  *(*`He` *= Helm,* `Ch` *= Chest,* `Lg` *= Leggings,* `Cp` *= Cape)*

#### Accessibility / Customization
- `Color of Outfit Names` & `Color of Wardrobe Names` *(Dropdown)*\
  Changes the color of outfit or wardrobe names in chat messages, respectively.\
  ***Options:*** `Aquamarine`, `Black`, `Blue`, `Brown`, `Cyan`, `DarkBlue`, `Green`, `Grey`, `LightBlue`, `Lime`, `Magenta`, `Maroon`, `Navy`, `Olive`, `Orange`, `Pink`, `Purple`, `ReaperRed`, `Red`, `Redbrewery`, `RossoCorsa`, `SeaGreen`, `Silver`, `Teal`, `Turquoise`, `WeafyGreen`, `White`, `Yellow`.
</details>

---
## Save Data
<details><summary></summary>

- Save data is stored as JSON at `ATLYSS/ATLYSS_Data/profileCollections/Vanity_Dresser/outfitData.json`.
  - `""` leaves the slot as-is on load, while `null` clears it.
  - `null` "SlotDye" leaves the slot as-is on load.
  - `null` "DyeInfo" undyes the slot on load.
  - When "SlotDye" evaluates to "Dye", "SlotDye" is set to `null`.
  - File formatting can be changed under `Misc > JsonFormatting` in the config file.

<!-- -->
- There is no limit to the number of outfits or wardrobes saved.

<!-- -->
- JSON is read once on game launch, then each time you invoke `/vd reload`.\
  It is written to with each call of `/vd save`, `/vd delete`, `/vd update`, `/vd rename`, `/vd renameWardrobe`.
</details>

---
## Mod Compatibility
<img src="https://gcdn.thunderstore.io/live/repository/icons/BepInEx-BepInExPack-5.4.2100.png" width="32"/> [BepInEx](https://thunderstore.io/c/atlyss/p/BepInEx/BepInExPack/): Allows modding. **\[REQUIRED\]**\
<img src="https://gcdn.thunderstore.io/live/repository/icons/Soggy_Pancake-AtlyssCommandLib-0.0.8.png" width="32"/> [AtlyssCommandLib](https://thunderstore.io/c/atlyss/p/Soggy_Pancake/AtlyssCommandLib/): Enables chat commands. **\[REQUIRED\]**

<!-- -->
<img src="https://gcdn.thunderstore.io/live/repository/icons/Nessie-EasySettings-1.2.1.png" width="32"/> [EasySettings](https://thunderstore.io/c/atlyss/p/Nessie/EasySettings/): Enables runtime modification of config settings through a menu. **\[OPTIONAL\]**\
<img src="https://gcdn.thunderstore.io/live/repository/icons/Catman232-Homebrewery-4.7.42.png" width="32"/> [Homebrewery](https://thunderstore.io/c/atlyss/p/Catman232/Homebrewery/): Enables saving/loading of HB's per slot dyes. **\[OPTIONAL\]**

<!-- -->
<img src="https://ccdn.thunderstore.io/live/repository/icons/Tanuki-Tanuki_Atlyss-2.4.0.png" width="32"/> [Tanuki Atlyss](https://thunderstore.io/c/atlyss/p/Tanuki/Tanuki_Atlyss/): Overrides AtlyssCommandLib's `/help` command. **\[CONFLICT\]**

---
## Credits
- **Kiseff** for making ATLYSS.
- **Soggy_Pancake**, **Marioalexsan**, **Nessie**, **Catman** for developing the frameworks this mod uses.
- **Marioalexsan**, **Catman**, **ZeinaKC**, **Soggy_Pancake** for pointing me to the resources needed to get started.
- **ZeinaKC**, **Catman**, **Marioalexsan**, **RadioReaper**, **Soggy_Pancake**, **WolfKann** for bouncing off feature ideas and code implementations.
- **ZeinaKC**, **RadioReaper**, **WeafyAnna** for testing & feedback.
- **WeafyAnna** for drawing the icon.
- **ZeinaKC** for iterating on the ReadMe.
- **ZeinaKC** for helping test dye synchronicity in multiplayer.
- **ZeinaKC** for tips on markdown formatting.
- **NunyaBusiness** for morale support.
- **Catman** for plunging me down the hellhole known as async.