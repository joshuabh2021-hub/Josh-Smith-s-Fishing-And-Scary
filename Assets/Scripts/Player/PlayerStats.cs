using System;
using System.Linq;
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

        public int price;

        public Color color;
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

    public void SetStat(PlayerStat stat)
    {
        for(int i = 0; i < playerStats.Count(); i++)
        {
            if (playerStats[i].name.Equals(stat.name))
            {
                playerStats[i] = stat;
            }
        }
    }
}
