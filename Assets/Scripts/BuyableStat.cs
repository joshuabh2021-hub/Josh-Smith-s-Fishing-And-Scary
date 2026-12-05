using UnityEngine;

public class BuyableStat : MonoBehaviour
{
    [SerializeField] private Player.PlayerStat[] statsToBuy;
    int currentIndex = 0;
    public void SetStat()
    {
        
        Player.instance.SetStat(statsToBuy[currentIndex]);
        currentIndex++;
    }
}
