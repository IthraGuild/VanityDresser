namespace VanityDresser;

[Flags]
internal enum Slots
{
    Helm = 1,
    Cape = 2,
    Chest = 4,
    Leggings = 8,
    Shield = 16
};

internal enum DefaultWardrobeOverrides
{
    None,
    Class,
    Name,
    Race,
    Slot
}

internal enum Colors
{
    Aquamarine,
    Black,
    Blue,
    Brown,
    Cyan,
    DarkBlue,
    Green,
    Grey,
    LightBlue,
    Lime,
    Magenta,
    Maroon,
    Navy,
    Olive,
    Orange,
    Pink,
    Purple,
    ReaperRed,
    Red,
    Redbrewery,
    RossoCorsa,
    SeaGreen,
    Silver,
    Teal,
    Turquoise,
    WeafyGreen,
    White,
    Yellow
}

internal enum HbDye
{
    NoDye,
    Dye,
    UnDye
}

internal enum HbBitOrder
{
    HeCpChLg,
    HeChCpLg,
    HeChLgCp
}