using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    private float xPositionToMoveTo = 0;
    [SerializeField] GridLayoutGroup shopListBody;    
    [SerializeField] TextMeshProUGUI moneyText;

    void Update()
    {
        moneyText.text = Player.instance.money.ToString();
        shopListBody.transform.localPosition = Vector2.Lerp(shopListBody.transform.localPosition,new Vector2(xPositionToMoveTo,0), Time.deltaTime * 3);
        GameManager.instance.UpdateMoney();
    }
    public void MoveRight()
    {
        float xValueToIncrementBy = shopListBody.spacing.x + shopListBody.cellSize.x;
        if(xPositionToMoveTo - xValueToIncrementBy > -shopListBody.transform.childCount * xValueToIncrementBy)
        {
            xPositionToMoveTo -= xValueToIncrementBy;
        }
    }
    public void MoveLeft()
    {
        float xValueToIncrementBy = shopListBody.spacing.x + shopListBody.cellSize.x;
        if(xPositionToMoveTo + xValueToIncrementBy < xValueToIncrementBy)
        {
            xPositionToMoveTo += xValueToIncrementBy;
        }
    }
    
    void OnDisable()
    {
        transform.localPosition = Vector3.zero;
    }
}
