using System.Runtime.CompilerServices;
using Homebrewery.Code.Component;
using Newtonsoft.Json;

namespace VanityDresser;

[JsonObject]
internal class HomebrewerySlotDyeInfo
{
    internal HomebrewerySlotDyeInfo()
    {
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal HomebrewerySlotDyeInfo(Slots slot, HbDye dyeState)
    {
        if (dyeState == HbDye.UnDye)
        {
            DyeInfo = null;
            return;
        }
        
        var temp = slot switch
        {
            Slots.Helm => CharDisplayManager._local._saveFile._helmDye,
            Slots.Cape => CharDisplayManager._local._saveFile._capeDye,
            Slots.Chest => CharDisplayManager._local._saveFile._chestDye,
            Slots.Leggings => CharDisplayManager._local._saveFile._legsDye,
            _ => new ColorAdjustShader_Profile()
        };

        //Set the fields individually since wholesale assigning doesn't work as expected
        DyeInfo?._hue = temp._hue;
        DyeInfo?._contrast = temp._contrast;
        DyeInfo?._brightness = temp._brightness;
        DyeInfo?._saturation = temp._saturation;
    }

    [JsonProperty] internal ColorAdjustShader_Profile? DyeInfo = new();

}