# Vanity Dresser Mod

Save/load vanity outfits.

Prototype build. Most planned features are present.

---

Double quotations, `""`, are not allowed in names, as CommandLib uses them to group contents into a single argument. This does allow for whitespace in names, however.

By default, empty vanity slots will not be loaded (leaves slot unchanged) while hidden vanity slots will clear their respective slot on load (removes the illusion). This behavior can be inverted by toggling `Invert Empty/Hidden Slot Behavior`. Note, the slot clear behavior is saved to outfits, not empty/hidden state; the toggle only affects how outfits are saved, not how they're loaded.

When `"optional:wardrobe"` is not provided to a command, `DefaultWardrobe` from the config file is implicitly provided instead.

By default, `DefaultWardrobe` is overriden to be your current character's slot number, effectively character specific wardrobes.

Chat messages use yellow for system defined names/values, cyan for user defined name/values, and red for error text.

---

## Chat Commands:

- `/vd`

Root command.

Aliases: `vanitydresser`

- `/vd save "outfit" "optional:wardrobe"`

Save your current vanity slots as "outfit" in "wardrobe".

Aliases: `sav`, `register`, `tag`, `add`

- `/vd update "outfit" "optiona:wardrobe"`

Save your current vanity slots to an existing outfit, overwriting its current contents.

Aliases: `upd`, `overwrite`, `rewrite`, `redo`

- `/vd load "outfit" "optional:wardrobe"`

Applies a saved outfit to your vanity slots, items not required. Performs nearest match for both `"outfit"` and `"optional:wardrobe"` when either is 3 characters or longer, respectively.

Aliases: `lod`, `equip`, `wear`, `use`

- `/vd delete "outfit" "optional:wardrobe"`

Removes the named outfit from save data.

Aliases: `del`, `remove`, `burn`

- `/vd rename "outfitFrom" "optional:wardrobeFrom" "outfitTo" "optional:wardrobeTo"`

Renames `"outfitFrom"` to `"outfitTo"`. 
For 3 arguments, `"optional:wardrobeTo"` is omitted and the rename is performed inplace.
For 4 arguments, the outfit is moved to `"optional:wardrobeTo"` in addition to being renamed.

Aliases: `rnm`

- `/vd renameWardrobe "wardrobeFrom" "wardrobeTo"`

Renames `"wardrobeFrom"` to `"wardrobeTo"`. If `"wardrobeTo"` exists, `"wardrobeFrom"` is merged into `"wardrobeTo"` and `"wardrobeTo"`'s name is updated.

Aliases: `rnw`, `renameWdr`, `migrate`, `merge`

- `/vd list "optional:wardrobe"`

Lists all saved outfits within a given wardrobe, newline separated. Performs nearest match when `"optional:wardrobe"` is 3 characters or longer.

Aliases: `lst`, `browse`

- `/vd listall`

Lists all saved outfits by wardrobe, newline separated.

Aliases: `lsa`, `browseall`

- `/vd listwardrobe`

Lists all wardrobes in save data, newline separated.

Aliases: `lsw`, `listWdr`, `listWardrobes`, `browseWdr`, `browseWardrobe`, `browseWardrobes`

- `/vd reload`

Reloads outfit data from the JSON file used to save outfits. Only useful if you want to manually edit the save data. Will fall back to already cached data if a parsing error occurs.

Aliases: `rld`, `initialize`, `init`, `refresh`

---

### EasySettings

- Toggle Wardrobe First Syntax

Switches around the chat command syntax from `"outfit" "optional:wardrobe"` to `"optional:wardrobe" "outfit"` while enabled.

- Default Wardrobe

When `"optional:wardrobe"` is not provided to a chat command, this string is used instead.

- Override Default with Character...

Overrides Default Wardrobe to be certain data from your current character, effectively creating character specific wardrobes. Sports options for Slot and Name.

- Invert Empty/Hidden Slot Behavior

Swaps the behavior of empty and hidden vanity slots when saving outfits. While enabled, empty slots will mean to clear the slot on load while hidden slots will mean to leave the slot as-is. Only affects how outfits are saved, not how they're loaded; this toggle has no effect on existing outfit behavior.

---

Save data is stored as JSON in `ATLYSS/ATLYSS_Data/profileCollections/Vanity_Dresser/outfitData.json`.

There is no limit to the number of outfits or wardrobes saved. 

JSON is read once on game launch, and each time you invoke `/vd reload`; it is written to with each call of `/vd save`/`/vd update`/`/vd rename`/`/vd renameWardrobe`/`/vd delete`.

---

### Credits

- Kiseff for making ATLYSS.
- Marioalexsan, Catman, ZeinaKC, Soggy_Pancake for pointing me to the resources needed to get started.
- ZeinaKC, Catman, Marioalexsan, Soggy_Pancake for bouncing off feature ideas and code implementations.
- ZeinaKC, WeafyAnna, RadioReaper for testing & feedback.
- WeafyAnna for drawing the icon.
- Soggy_Pancake, Marioalexsan, Nessie for developing the frameworks this mod uses.
- NunyaBusiness for morale support.
- Catman for plunging me down the hellhole known as async.
