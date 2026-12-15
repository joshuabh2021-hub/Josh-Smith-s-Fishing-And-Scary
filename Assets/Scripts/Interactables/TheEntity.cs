using UnityEngine;

public class TheEntity : MonoBehaviour, IInteractable
{
    public void Interact() // when this block is interacted with
    {
        GameManager.instance.ChangeLevel("selling");
    }


}
