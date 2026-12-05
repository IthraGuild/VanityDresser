# Vanity Dresser Mod

Save/load vanity outfits.

Prototype build. Core features are present, polish is not.

---

Usage:

/vd save "outfitName"

Save your current vanity slots as "outfitName". Cannot contain whitespace.

/vd load "outfitName"

Applies saved vanity slots, items not necessary.

/vd list

Lists all saved outfits in chat, newline separated.

/vd delete "outfitName"

Removes the named outfit from save data.

---

Save data is stored as JSON in `ATLYSS/ATLYSS_Data/profileCollections/Vanity_Dresser/outfitData.json`

There is no limit to the number of outfits saved. 

JSON is read once on game launch; it is written to with each call of save/delete.