using GrindCity.ScriptableObjects;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace GrindCity.Player
{
    /// <summary>
    /// A plain C# class to hold all statistics and data for a single player.
    /// </summary>
    [System.Serializable]
    public class PlayerStats
    {
        public string PlayerName;
        public CharacterRole Role;

        public event Action OnStatsChanged;

        // Core Stats
        private int cash;
        private int cred;
        private int influence;
        private int level;

        // Properties & Inventory
        public List<PropertyData> OwnedProperties { get; private set; }

        // Stat Properties with event triggers
        public int Cash
        {
            get => cash;
            private set { cash = value; OnStatsChanged?.Invoke(); }
        }
        public int Cred
        {
            get => cred;
            private set { cred = value; OnStatsChanged?.Invoke(); }
        }
        public int Influence
        {
            get => influence;
            private set { influence = value; OnStatsChanged?.Invoke(); }
        }
        public int Level
        {
            get => level;
            private set { level = value; OnStatsChanged?.Invoke(); }
        }

        public PlayerStats(string name, CharacterRole role, int startingCash)
        {
            PlayerName = name;
            Role = role;

            // Initialize stats
            cash = startingCash;
            cred = 0;
            influence = 50;
            level = 1;

            OwnedProperties = new List<PropertyData>();
        }

        // Methods to modify stats
        public void AddCash(int amount)
        {
            if (amount < 0) return;
            Cash += amount;
            Debug.Log($"{PlayerName} gained {amount} cash. Total: {Cash}");
        }

        public void SubtractCash(int amount)
        {
            if (amount < 0) return;
            Cash -= amount;
            Debug.Log($"{PlayerName} lost {amount} cash. Total: {Cash}");
        }

        public void AddCred(int amount)
        {
            if (amount < 0) return;
            Cred += (int)(amount * Role.CredGainMultiplier);
            Debug.Log($"{PlayerName} gained {amount} cred. Total: {Cred}");
            CheckForLevelUp();
        }

        public void AddInfluence(int amount)
        {
            if (amount < 0) return;
            Influence += (int)(amount * Role.InfluenceGainMultiplier);
            Debug.Log($"{PlayerName} gained {amount} influence. Total: {Influence}");
        }

        public void AddProperty(PropertyData property)
        {
            OwnedProperties.Add(property);
            OnStatsChanged?.Invoke();
        }

        private void CheckForLevelUp()
        {
            // Example leveling logic: 1000 Cred per level
            int requiredCred = Level * 1000;
            if (Cred >= requiredCred)
            {
                Level++;
                Cred -= requiredCred; // Reset cred for the new level or just keep accumulating
                Debug.Log($"{PlayerName} leveled up to Level {Level}!");
                // Could trigger a level up event/UI here
            }
        }
    }
}
