namespace VanityDresser;

internal static class CommandsHelper
{
    //Command strings and their aliases
    
    internal const string CmdRoot = "vd";
    internal const string CmdRootAlias = "VanityDresser";
    internal const string CmdSave = "save";
    internal static readonly string[] CmdSaveAlias = 
        ["sav", 
        "register", 
        "tag",
        "add"];
    internal const string CmdLoad = "load";
    internal static readonly string[] CmdLoadAlias = 
        ["lod", 
        "equip", 
        "wear",
        "use"];
    internal const string CmdDelete = "delete";
    internal static readonly string[] CmdDeleteAlias = 
        ["del",
        "rmv",
        "remove", 
        "burn"];
    internal const string CmdUpdate = "update";
    internal static readonly string[] CmdUpdateAlias =
        ["upd",
        "overwrite", 
        "rewrite", 
        "redo"];
    internal const string CmdRename = "rename";
    internal static readonly string[] CmdRenameAlias =
        ["rnm",
        "move"];
    internal const string CmdRenameWardrobe = "renameWardrobe";
    internal static readonly string[] CmdRenameWardrobeAlias =
        ["rnw",
        "renameWdr",
        "migrate",
        "merge"];
    internal const string CmdList = "list";
    internal static readonly string[] CmdListAlias = 
        ["lst", 
        "browse",
        "search"];
    internal const string CmdListAll = "listAll";
    internal static readonly string[] CmdListAllAlias = 
        ["lsa", 
        "browseAll",
        "searchAll"];
    internal const string CmdListWardrobe = "listWardrobe";
    internal static readonly string[] CmdListWardrobeAlias =
        ["lsw",
        "listWdr",
        "listWardrobes",
        "browseWdr",
        "browseWardrobe",
        "browseWardrobes",
        "searchWdr",
        "searchWardrobe",
        "searchWardrobes"];
    internal const string CmdReload = "reload";
    internal static readonly string[] CmdReloadAlias = 
        ["rld", 
        "initialize", 
        "init",
        "refresh"];

    //Text formatting
    
    private static string ColorCode(Colors clr) => clr switch
    {
        Colors.Aquamarine => "7fd",
        Colors.Black => "000",
        Colors.Blue => "00f",
        Colors.Brown => "a22",
        Colors.Cyan => "0ff",
        Colors.DarkBlue => "00a",
        Colors.Green => "080",
        Colors.Grey => "888",
        Colors.LightBlue => "ade",
        Colors.Lime => "0f0",
        Colors.Magenta => "f0f",
        Colors.Maroon => "800",
        Colors.Navy => "008",
        Colors.Olive => "880",
        Colors.Orange => "fa0",
        Colors.Pink => "fcc",
        Colors.Purple => "808",
        Colors.ReaperRed => "b15",
        Colors.Red => "f00",
        Colors.Redbrewery => "d40",
        Colors.RossoCorsa => "e4002b", //Catman's favorite color, unshortened as a treat
        Colors.SeaGreen => "285",
        Colors.Silver => "ccc",
        Colors.Teal => "088",
        Colors.Turquoise => "4ed",
        Colors.WeafyGreen => "7b8",
        Colors.White => "fff",
        Colors.Yellow => "ff0",
        _ => "fff"
    };
    
    internal static readonly string ClrHnt = ColorCode(Colors.Cyan);
    internal static readonly string ClrMsg = ColorCode(Colors.Yellow);
    internal static readonly string ClrErr = ColorCode(Colors.Red);
    internal static string ClrOut => ColorCode(VanityDresser.OutfitColor.Value);
    private static string ClrWdr => ColorCode(VanityDresser.WardrobeColor.Value);
    
    internal static string ClrTxt(string text, string color) => $"<color=#{color}>{text}</color>";
    
    internal static string WrapWardrobe(string? wardrobe) => 
        wardrobe == null 
            ? string.Empty 
            : $"{ClrTxt("[", ClrMsg)}{ClrTxt(wardrobe, ClrWdr)}{ClrTxt("]", ClrMsg)}";
    
    internal static string OrderOutfitWardrobe(string outfit, 
        string? wardrobe) => 
        wardrobe == null ? 
            $"{ClrTxt(outfit, ClrOut)}" : 
            (VanityDresser.WardrobeFirst.Value
                ? $"{WrapWardrobe(wardrobe)} {ClrTxt(outfit, ClrOut)}"
                : $"{ClrTxt(outfit, ClrOut)} {WrapWardrobe(wardrobe)}");

    //Common terms & phrases
    
    internal static string TermSeparator => ClrTxt(", ", ClrMsg);
    internal const string TermUsage = "Usage: /";
    internal const string TermWardrobe = "\"wardrobe\"";
    internal const string TermOptionalWardrobe = "\"optional:wardrobe\"";
    internal const string TermOutfit = "\"outfit\"";
    internal const string TermOptionalOutfit = "\"optional:outfit\"";
    private const string TermOptionalBitFlag = "\"optional:saveDye(bitFlag)\"";
    internal const string TermOptionalHBitField = "\"optional:saveHBDye(hbitField)\"";

    private static string PhraseOptionalFlags(string? bitFlag, string? bitField) => 
        $"{(bitFlag != null ? $" {bitFlag}" : string.Empty)}{(bitField != null ? $" {bitField}" : string.Empty)}";
    
    private static string PhraseOptionalTerms(bool wardrobeFirst, string outfit = TermOutfit, 
        string wardrobe = TermOptionalWardrobe,
        string? bitFlag = null,
        string? bitField = null) => 
        wardrobeFirst
            ? ClrTxt($"{(VanityDresser.AlwaysUseDefault.Value ? string.Empty : $"{wardrobe} ")}{outfit}" +
                     $"{PhraseOptionalFlags(bitFlag, bitField)}", ClrHnt)
            : ClrTxt($"{outfit}{(VanityDresser.AlwaysUseDefault.Value ? string.Empty : $" {wardrobe}")}" +
                     $"{PhraseOptionalFlags(bitFlag, bitField)}", ClrHnt);
    
    internal static string PhraseCommandUsage(string command, bool hasFlags = false) => 
        $"{ClrTxt($"{TermUsage}{CmdRoot} {command}", ClrMsg)} {(hasFlags 
            ? PhraseOptionalTerms(VanityDresser.WardrobeFirst.Value,
            TermOutfit, 
            TermOptionalWardrobe, 
            TermOptionalBitFlag, 
            VanityDresser.HomebreweryPresent 
                ? TermOptionalHBitField 
                : null) 
            : PhraseOptionalTerms(VanityDresser.WardrobeFirst.Value))}";
    
    internal static string PhraseRenameUsage => 
        $"{ClrTxt($"{TermUsage}{CmdRoot} {CmdRename}", ClrMsg)} " +
        $"{PhraseOptionalTerms(VanityDresser.WardrobeFirst.Value, 
            "\"outfitFrom\"", 
            "\"optional:wardrobeFrom\"")} " +
        $"{PhraseOptionalTerms(VanityDresser.WardrobeFirst.Value, 
            "\"outfitTo\"", 
            "\"optional:wardrobeTo\"")}";
    
    internal static string PhraseListUsage => 
        $"{ClrTxt($"{TermUsage}{CmdRoot} {CmdList}", ClrMsg)} " +
        $"{PhraseOptionalTerms(true, TermOptionalOutfit)}";

    internal static string PhraseListWardrobeUsage =>
        $"{ClrTxt($"{TermUsage}{CmdRoot} {CmdListWardrobe}" + 
                  $"{(VanityDresser.AlwaysUseDefault.Value ? string.Empty : $" {TermOptionalWardrobe}")}", 
            ClrMsg)}";
    
    //Error reporting

    internal static string InvalidArgLength(string expected, int received) => 
        $"{ClrTxt("Expected ", ClrErr)}{ClrTxt(expected, ClrHnt)}" +
        $"{ClrTxt(" argument(s), but received ", ClrErr)}" +
        $"{ClrTxt(received.ToString(), ClrHnt)}{ClrTxt(".", ClrErr)}";
    
    private static string InvalidBitFlag(string text) => 
        $"{ClrTxt("Failed to parse ", ClrErr)}{ClrTxt(text, ClrHnt)}" +
        $"{ClrTxt(" as a bit flag. Expected ", ClrErr)}{ClrTxt("0", ClrHnt)}" +
        $"{ClrTxt(" or ", ClrErr)}{ClrTxt("1", ClrHnt)}{ClrTxt(".", ClrErr)}";
    
    private static string InvalidBitField(string text) =>
        $"{ClrTxt("Failed to parse ", ClrErr)}{ClrTxt(text, ClrHnt)}" +
        $"{ClrTxt(" as a bit field. Expected four ", ClrErr)}{ClrTxt("0", ClrHnt)}" +
        $"{ClrTxt("s and/or ", ClrErr)}{ClrTxt("1", ClrHnt)}{ClrTxt("s (i.e. ", ClrErr)}" +
        $"{ClrTxt("1011", ClrHnt)}{ClrTxt(").", ClrErr)}";
    
    internal static string NullError(string func) => 
        $"{ClrTxt("Null error message encountered in ", ClrErr)}{ClrTxt(func, ClrHnt)}" +
        $"{ClrTxt(" command. Notify the author!", ClrErr)}";
    
    internal static string UnhandledCase(int caseNum, string func) => 
        $"{ClrTxt("Unhandled case ", ClrErr)}{ClrTxt(caseNum.ToString(), ClrHnt)}" +
        $"{ClrTxt(" reached in ", ClrErr)}{ClrTxt(func, ClrHnt)}" +
        $"{ClrTxt(" command. Notify the author!", ClrErr)}";

    //Helpers for parsing bit fields

    private static bool ParseBit(char text, out bool bit)
    {
        switch (text)
        {
            case '0':
                bit = false;
                break;
            case '1':
                bit = true;
                break;
            default:
                bit = false;
                return false;
        }
        return true;
    }
    
    private static bool ParseBit(char text, out HbDye bit)
    {
        switch (text)
        {
            case '0':
                bit = HbDye.NoDye;
                break;
            case '1':
                bit = HbDye.Dye;
                break;
            case 'X':
            case 'x':
                bit = HbDye.UnDye;
                break;
            default:
                bit = HbDye.NoDye;
                return false;
        }
        return true;
    }
    
    private static bool ParseHbFlags(string text, out HomebrewerySlotDyeState? flag)
    {
        flag = new HomebrewerySlotDyeState();

        var helmIndex = 0;
        var chestIndex = 1;
        var leggingsIndex = 2;
        var capeIndex = 3;

        switch (VanityDresser.HbDyeHBitFieldOrder.Value)
        {
            case HbBitOrder.HeChLgCp:
                helmIndex = 0;
                chestIndex = 1;
                leggingsIndex = 2;
                capeIndex = 3;
                break;
            case HbBitOrder.HeCpChLg:
                helmIndex = 0;
                capeIndex = 1;
                chestIndex = 2;
                leggingsIndex = 3;
                break;
            case HbBitOrder.HeChCpLg:
                helmIndex = 0;
                chestIndex = 1;
                capeIndex = 2;
                leggingsIndex = 3;
                break;
        }

        if (text.Length == 4 
            && ParseBit(text[helmIndex], out flag.Helm) 
            && ParseBit(text[chestIndex], out flag.Chest) 
            && ParseBit(text[leggingsIndex], out flag.Leggings)
            && ParseBit(text[capeIndex], out flag.Cape))
        {
            return true;
        }

        flag = null;
        return false;
    }

    private static bool CheckBitField(ref string? err, 
        ref bool foundDyeFlag, 
        ref bool foundHbFlags, 
        ref bool saveDye, 
        ref HomebrewerySlotDyeState? saveHbDye,
        string arg)
    {
        if (!foundDyeFlag && arg.Length == 1)
        {
            if(ParseBit(arg[0], out saveDye))
            {
                foundDyeFlag = true;
            }
            else
            {
                err = InvalidBitFlag(arg);
                return false;
            }
        }
        else if (VanityDresser.HomebreweryPresent && !foundHbFlags)
        {
            if (ParseHbFlags(arg, out saveHbDye))
            {
                foundHbFlags = true;
            }
            else
            {
                err = InvalidBitField(arg);
                return false;
            }
        }
        else
        {
            err = InvalidBitFlag(arg);
            return false;
        }

        return true;
    }
    
    //Command arg parsing
    
    internal static bool CheckArgsSaveUpdate(string[] args, 
        out string? err, 
        out string outfit, 
        out string? wardrobe, 
        out bool saveDye, 
        out HomebrewerySlotDyeState? saveHbDye)
    {
        var foundDyeFlag = false;
        var foundHbFlags = false;
        
        err = null;
        outfit = string.Empty;
        wardrobe = null;
        saveDye = true;
        saveHbDye = null;
        
        switch (args.Length)
        {
            case 1:
                outfit = args[0];
                break;
            case 2:
                //No optional:wardrobe, read as bit flag/field
                if (VanityDresser.AlwaysUseDefault.Value)
                {
                    if (!CheckBitField(ref err, 
                            ref foundDyeFlag, 
                            ref foundHbFlags,
                            ref saveDye,
                            ref saveHbDye,
                            args[1]))
                    {
                        return false;
                    }

                    goto case 1;
                }
                
                //Yes optional:wardrobe, flip syntax order
                if (VanityDresser.WardrobeFirst.Value)
                {
                    wardrobe = args[0];
                    outfit = args[1];
                    break;
                }
                
                //Yes optional:wardrobe
                wardrobe = args[1];
                
                goto case 1;
            case 3:
                if (!VanityDresser.HomebreweryPresent && VanityDresser.AlwaysUseDefault.Value)
                {
                    goto default;
                }
                
                if (!CheckBitField(ref err, 
                        ref foundDyeFlag, 
                        ref foundHbFlags,
                        ref saveDye,
                        ref saveHbDye,
                        args[2]))
                {
                    return false;
                }
                
                goto case 2;
            case 4:
                if (!VanityDresser.HomebreweryPresent || VanityDresser.AlwaysUseDefault.Value)
                {
                    goto default;
                }
                
                if (!CheckBitField(ref err, 
                        ref foundDyeFlag, 
                        ref foundHbFlags,
                        ref saveDye,
                        ref saveHbDye,
                        args[3]))
                {
                    return false;
                }
                
                goto case 3;
            default:
                err = InvalidArgLength(
                    VanityDresser.HomebreweryPresent && !VanityDresser.AlwaysUseDefault.Value 
                        ? "1 - 4" 
                        : VanityDresser.HomebreweryPresent || !VanityDresser.AlwaysUseDefault.Value 
                            ? "1 - 3" 
                            : "1 - 2", 
                    args.Length);
                return false;
        }

        return true;
    }

    internal static bool CheckArgsLoadDelete(string[] args, out string? err, out string outfit, out string? wardrobe)
    {
        err = null;
        outfit = string.Empty;
        wardrobe = null;
        
        switch (args.Length)
        {
            case 1:
                outfit = args[0];
                break;
            case 2:
                if (VanityDresser.AlwaysUseDefault.Value)
                {
                    goto default;
                }
                
                if (VanityDresser.WardrobeFirst.Value)
                {
                    wardrobe = args[0];
                    outfit = args[1];
                    break;
                }

                wardrobe = args[1];
                goto case 1;
            default:
                err = InvalidArgLength(!VanityDresser.AlwaysUseDefault.Value ? "1 - 2" : "1", args.Length);
                return false;
        }

        return true;
    }
}