using UnityEngine;

namespace GrindCity.ScriptableObjects
{
    public enum CitySection
    {
        TheBlock,
        StudioRow,
        Downtown,
        LuxuryHills
    }

    /// <summary>
    /// Holds the data for a single buyable property tile.
    /// </summary>
    [CreateAssetMenu(fileName = "NewProperty", menuName = "Grind City/Property Data")]
    public class PropertyData : ScriptableObject
    {
        [Header("Info")]
        public string PropertyName;
        [TextArea(3, 5)]
        public string Description;
        public CitySection Section;

        [Header("Financials")]
        public int PurchaseCost;
        public int BaseRent;
        // Could be expanded with upgrade costs and rents
        // public int[] UpgradeCosts;
        // public int[] RentByLevel;

        [Header("Visuals")]
        public Sprite PropertyImage;
        public Color SectionColor = Color.white;
    }
}
