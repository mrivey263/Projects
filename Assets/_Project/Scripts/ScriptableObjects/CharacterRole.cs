using UnityEngine;

namespace GrindCity.ScriptableObjects
{
    /// <summary>
    /// Defines a character role with its unique passive abilities.
    /// </summary>
    [CreateAssetMenu(fileName = "NewCharacterRole", menuName = "Grind City/Character Role")]
    public class CharacterRole : ScriptableObject
    {
        [Header("Role Details")]
        public string RoleName;
        [TextArea(3, 5)]
        public string Description;
        public Sprite Avatar;

        [Header("Passive Abilities")]
        [Tooltip("e.g., 1.1 for a 10% bonus")]
        public float IncomeMultiplier = 1f;

        [Tooltip("e.g., 1.1 for a 10% bonus")]
        public float CredGainMultiplier = 1f;

        [Tooltip("e.g., 1.1 for a 10% bonus")]
        public float InfluenceGainMultiplier = 1f;

        [Tooltip("How many turns to skip jail for free")]
        public int FreeJailSkips = 0;
    }
}
