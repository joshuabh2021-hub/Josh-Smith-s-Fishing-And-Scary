using UnityEngine;

public class TheEntity : MonoBehaviour, IInteractable
{
    public void Interact() // when this block is interacted with
    {
        Debug.Log("Sell Fish To Entity"); // insert code for selling fish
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
