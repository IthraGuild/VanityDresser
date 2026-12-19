using System.Runtime.CompilerServices;
using Homebrewery.Code.Component;
using Newtonsoft.Json;

namespace VanityDresser;

[JsonObject]
internal class HomebrewerySlotDye
{
    internal HomebrewerySlotDye()
    {
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal HomebrewerySlotDye(Slots slot)
    {
        ColorAdjustShader_Profile temp = new();
        switch (slot)
        {
            case Slots.Helm:
                temp = CharDisplayManager._local._saveFile._helmDye;
                break;
            case Slots.Chest:
                temp = CharDisplayManager._local._saveFile._chestDye;
                break;
            case Slots.Leggings:
                temp = CharDisplayManager._local._saveFile._legsDye;
                break;
            case Slots.Cape:
                temp = CharDisplayManager._local._saveFile._capeDye;
                break;
            case Slots.Shield:
            default:
                break;
        }

        //Set the fields individually since wholesale assigning doesn't work as expected
        DyeInfo._hue = temp._hue;
        DyeInfo._contrast = temp._contrast;
        DyeInfo._brightness = temp._brightness;
        DyeInfo._saturation = temp._saturation;
    }

    [JsonProperty] internal ColorAdjustShader_Profile DyeInfo = new();

}