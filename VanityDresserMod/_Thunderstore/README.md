# Vanity Dresser Mod

Save/load vanity outfits.

Prototype build. Core features are present, some polish.

---

Whitespace is used to delimit arguments, therefore not allowed in names.

When "optional:wardrobe" is not provided to a command, DefaultWardrobe from the config file is implicitly provided instead.

By default, DefaultWardrobe is overriden to be your current character's slot number, effectively character specific wardrobes.

Chat messages use yellow for system defined names/values, cyan for user defined name/values, and red for error text.

---

## Chat Commands:

- `/vd`

Root command.

Aliases: `vanitydresser`

- `/vd save "outfit" "optional:wardrobe"`

Save your current vanity slots as "outfit" in "wardrobe".

Aliases: `sav`, `register`, `tag`

- `/vd load "outfit" "optional:wardrobe"`

Applies saved vanity slots, items not necessary.

Aliases: `lod`, `equip`, `wear`

- `/vd delete "outfit" "optional:wardrobe"`

Removes the named outfit from save data.

Aliases: `del`, `remove`, `burn`

- `/vd list "optional:wardrobe"`

Lists all saved outfits within a given wardrobe, newline separated.

Aliases: `lst`, `browse`, `catalogue`

- `/vd listall`

Lists all saved outfits by wardrobe, newline separated.

Aliases: `lsa`, `browseall`, `catalogueall`

- `/vd reload`

Reloads outfit data from the JSON file used to save it. Only useful if you want to manually edit the save data. Will fall back to already cached data if a parsing error occurs.

Aliases: `rld`, `initialize`, `init`

---

### EasySettings

- Toggle Wardrobe First Syntax

Switches around the chat command syntax from `"outfit" "optional:wardrobe"` to `"optional:wardrobe" "outfit"` while enabled.

- Default Wardrobe

When `"optional:wardrobe"` is not provided to a chat command, this string is used instead.

- Override Default with Current Character Slot

Overrides Default Wardrobe to be your current character's slot number, effectively creating character specific wardrobes.

---

Save data is stored as JSON in `ATLYSS/ATLYSS_Data/profileCollections/Vanity_Dresser/outfitData.json`

There is no limit to the number of outfits saved. 

JSON is read once on game launch, and each time you invoke `/vd reload`; it is written to with each call of `/vd save`/`/vd delete`.

---

### Credits

- Kiseff for making ATLYSS.
- Marioalexsan, Catman, ZeinaKC, Soggy_Pancake for pointing me to the resources needed to get started.
- ZeinaKC, Catman, Marioalexsan, Soggy_Pancake for bouncing off feature ideas and code implementations.
- ZeinaKC, WeafyAnna for testing feedback.
- Soggy_Pancake, Marioalexsan, Nessie for developing the frameworks this mod uses.
- RadioReaper, NunyaBusiness for morale support.
