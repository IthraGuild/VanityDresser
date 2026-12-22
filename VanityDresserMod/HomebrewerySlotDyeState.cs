namespace VanityDresser;

internal class HomebrewerySlotDyeState
{
    internal HomebrewerySlotDyeState()
    {
    }

    internal HomebrewerySlotDyeState(bool save)
    {
        if (save)
        {
            Helm = HbDye.Dye;
            Chest = HbDye.Dye;
            Leggings = HbDye.Dye;
            Cape = HbDye.Dye;
        }
        else
        {
            Helm = HbDye.NoDye;
            Chest = HbDye.NoDye;
            Leggings = HbDye.NoDye;
            Cape = HbDye.NoDye;
        }
    }
    
    internal HbDye Helm = HbDye.UnDye;
    internal HbDye Chest = HbDye.UnDye;
    internal HbDye Leggings = HbDye.UnDye;
    internal HbDye Cape = HbDye.UnDye;
}