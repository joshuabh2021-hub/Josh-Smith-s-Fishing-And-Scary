using System;
using UnityEngine;

public partial class Player: MonoBehaviour
{
    [SerializeField] private PlayerStat[] playerStats;
    [Serializable]
    public struct PlayerStat
    {
        public string name;
        public string statString;
        public float statFloat;
    }


    public PlayerStat GetStat(string statName)
    {
        foreach(PlayerStat stat in playerStats)
        {
            if ( stat.name.Equals(statName))
            {
                return stat;
            }
        }
        return new PlayerStat();
    }
}
