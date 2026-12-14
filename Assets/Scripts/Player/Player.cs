using UnityEngine;

public partial class Player : MonoBehaviour //partial class, allows code to be organised into different "scripts" although they are apart of the same system
{
    public static Player instance;
    public int money =  0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        instance = this;
        InitializeMovement(); // calls the InitializeMovement function. this is found in the "PlayerMovement" script as it is apart of our Player Script
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();// calls the handle movement function. this is found in the "PlayerMovement" script as it is apart of our Player Script
        HandleInteractions(); //calls the handleInteractions function. this is found in the "playerInteractions.cs" script as it is apart of our player script
    }

    void OnEnable()// when the player is enabled
    {
        transform.position = new Vector2(0,-1);
    }
}
