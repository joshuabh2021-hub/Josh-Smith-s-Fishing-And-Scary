using UnityEngine;

public class Shop : MonoBehaviour,IInteractable
{
    public void Interact() // when this block is interacted with
    {
        GameManager.instance.ChangeLevel("shopping");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
