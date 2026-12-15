using UnityEngine;

public class OceanCage : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        GameManager.instance.ChangeLevel("fishing"); // changes the level to fishing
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
