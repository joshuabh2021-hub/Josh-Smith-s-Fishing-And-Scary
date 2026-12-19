using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyableStat : MonoBehaviour
{
    [SerializeField] private Player.PlayerStat[] statsToBuy;
    int currentIndex = 0;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Image itemImage;
    public void SetStat()
    {
        if(currentIndex < statsToBuy.Count() && Player.instance.money >= statsToBuy[currentIndex].price)
        {
             Player.instance.SetStat(statsToBuy[currentIndex]);
             Player.instance.money -= statsToBuy[currentIndex].price;
             itemImage.color = statsToBuy[currentIndex].color;
             currentIndex++;
             itemImage.transform.localScale = new Vector2(0.75f,0.75f);
             RefreshDescription();
             GameManager.instance.gameAudioSource.clip = GameManager.instance.buyingAudio;
             GameManager.instance.gameAudioSource.Play();
        }
       
    }

    void Start()
    {
        nameText.text =  statsToBuy[currentIndex].name;
        RefreshDescription();
    }

    void Update()
    {
        itemImage.transform.localScale = Vector2.Lerp(itemImage.transform.localScale,Vector2.one,Time.deltaTime * 7);
    }

    void RefreshDescription()
    {
        if(currentIndex < statsToBuy.Count())
        {
            descriptionText.text = Player.instance.GetStat(statsToBuy[currentIndex].name).statFloat.ToString() + "  >  " + statsToBuy[currentIndex].statFloat.ToString();
            descriptionText.text = descriptionText.text + "\n \n \n \n" + "Cost: $" + statsToBuy[currentIndex].price.ToString();
        }
        else
        {
            descriptionText.text = "MAX" + "\n" +  Player.instance.GetStat(statsToBuy[statsToBuy.Count() - 1].name).statFloat.ToString();
        }

        
    }


}
