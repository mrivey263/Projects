using UnityEngine;
using System.Collections.Generic;

namespace GrindCity.ScriptableObjects
{
    public enum StatEffectType { Cash, Cred, Influence, Turns }
    public enum EventType { Positive, Negative, Choice, Battle, Seasonal }

    [System.Serializable]
    public struct StatChange
    {
        public StatEffectType Stat;
        public int Amount; // Can be negative
    }

    [System.Serializable]
    public struct EventChoice
    {
        public string ChoiceText;
        public List<StatChange> Consequences;
        [Tooltip("Text to show after the choice is made, e.g., 'You won the case!'")]
        public string ResolutionText;
    }

    /// <summary>
    /// Defines the data for a single event card.
    /// </summary>
    [CreateAssetMenu(fileName = "NewEvent", menuName = "Grind City/Event Card Data")]
    public class EventCardData : ScriptableObject
    {
        [Header("Card Info")]
        public string Title;
        [TextArea(3, 5)]
        public string Description;
        public EventType Type;

        [Header("Visuals")]
        public Sprite CardArt;
        // Hook for particle effects, e.g., "GoldSparks"
        public string ParticleEffectName;
        // Hook for sfx, e.g., "ChaChing"
        public string SoundEffectName;

        [Header("Direct Effects")]
        [Tooltip("Effects applied automatically if this is not a Choice event.")]
        public List<StatChange> DirectEffects;

        [Header("Choice-Based Effects")]
        [Tooltip("If this is a Choice event, define the options here.")]
        public List<EventChoice> Choices;

        // Example of how you might tie this to a character role
        [Header("Role Bonus")]
        public CharacterRole BonusRole;
        public List<StatChange> BonusEffects;
    }
}
