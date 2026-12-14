using TMPro;
using UnityEngine;

public class MoneyTextElement : MonoBehaviour
{
    TextMeshProUGUI moneyText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.OnMoneyUpdate += UpdateMoneyText;
        moneyText = GetComponent<TextMeshProUGUI>();
        UpdateMoneyText();
    }

    void UpdateMoneyText()
    {
        moneyText.text = "$" + Player.instance.money.ToString();
    }

    void OnDestroy()
    {
        GameManager.OnMoneyUpdate -= UpdateMoneyText;
    }
}
