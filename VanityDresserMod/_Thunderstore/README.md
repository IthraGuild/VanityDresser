# Vanity Dresser Mod

Save/load vanity outfits.

Prototype build. Core features are present, some polish.

---

Whitespace is used to delimit arguments, therefore not allowed in names.

When "optional:wardrobe" is not provided to a command, DefaultWardrobe from the config file is implicitly provided instead.

By default, DefaultWardrobe is overriden to be your current character's slot number, effectively character specific wardrobes.

Chat messages use yellow for system defined names/values, cyan for user defined name/values, and red for error text.

---

## Basic Commands:

`/vd`

Root command.

Aliases: `vanitydresser`

`/vd save "outfit" "optional:wardrobe"`

Save your current vanity slots as "outfit" in "wardrobe".

Aliases: `sav`, `register`, `tag`

`/vd load "outfit" "optional:wardrobe"`

Applies saved vanity slots, items not necessary.

Aliases: `lod`, `equip`, `wear`

`/vd delete "outfit" "optional:wardrobe"`

Removes the named outfit from save data.

Aliases: `del`, `remove`, `burn`

`/vd list "optional:wardrobe"`

Lists all saved outfits within a given wardrobe, newline separated.

Aliases: `lst`, `browse`, `catalogue`

`/vd listall`

Lists all saved outfits by wardrobe, newline separated.

Aliases: `lsa`, `browseall`, `catalogueall`

## Power Commands

`/vd reload`

Reloads outfit data from the JSON file used to save it. Only useful if you want to manually edit the save data. Will fall back to already cached data if a parsing error occurs.

Aliases: `rld`, `initialize`, `init`

`/vd wardrobefirst`

Toggles WardrobeFirst in config settings. Swaps the syntax order from "outfit" "optional:wardrobe" to "optional:wardrobe" "outfit".

Aliases: `wdf`, `flipsyntax`, `syntaxflip`

`/vd defaultwardrobe "wardrobe"`

Sets the DefaultWardrobe config setting. This wardrobe will be used if you don't provide any for "optional:wardrobe" arguments.

Aliases: `dwd`, `default`

`/vd wardrobeischarslot`

Toggles DefaultWardrobeIsCharacterSlot config setting. Overrides DefaultWardrobe to be your current character's slot number.

Aliases: `wcs`, `char`, `character`, `charslot`, `characterslot`, `wardrobeisslot`, `wardrobeischar`, `wardrobeischaracterslot`, `defaultwardrobeisslot`, `defaultwardrobeischar`, `defaultwardrobeischaracter`, `defaultwardrobeischarslot`, `defaultwardrobeischaracterslot`

`/vd currentwardrobe`

Displays the current DefaultWardrobe, accounting for override. Additionally, displays the state of override flag(s).

Aliases: `cwd`, `current`

---

Save data is stored as JSON in `ATLYSS/ATLYSS_Data/profileCollections/Vanity_Dresser/outfitData.json`

There is no limit to the number of outfits saved. 

JSON is read once on game launch, and each time you invoke `/vd reload`; it is written to with each call of `/vd save`/`/vd delete`.