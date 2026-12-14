using System.Collections.Generic;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Unity.Mathematics;
using System;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject homeBaseLevel;
    [SerializeField] private GameObject fishingLevel;
    [SerializeField] private Rigidbody2D fishingWorldSpace;
    [SerializeField] private GameObject preppingLevel;
    [SerializeField] private GameObject shopLevel;
    [SerializeField] private GameObject sellingLevel;
    public static GameManager instance;

    float tileSize = 100;
    int fishPerTile = 40;

    public float divingSpeedThisLevel; // the speed in which the background and the fish move during fishing

    private List<Fish> fishInBucket = new List<Fish>();


    public int depth = 0; 
    [SerializeField] private GameObject[] fishesToSpawn;

    [SerializeField] private ParalaxBackground[] backGrounds;
    [SerializeField] private float timeBetweenSpawns = 5;
    //float spawnTimer = 0;

    float yPositionUntilNextSpawn = 0;

    [SerializeField] private TextMeshProUGUI depthText;


    public Image bucketImage;
    [SerializeField] private TextMeshProUGUI bucketText;

    [SerializeField] private float[] depthAreas;

    private int priceOfBucketWhenSold = 0;

    public float fishingXBounds;

    public static event Action<int> OnBucketUpdate;

    private enum GameStates // the states in which the game can be in
    {
        mainMenu,
        lobby,
        fishing,
        prepping,
        shopping,
        selling
    }

    private GameStates state = GameStates.lobby; // current game state
    public static event Action OnMoneyUpdate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() // on game start
    {
        instance = this;
        
    }

    public void HandleFishing() // handles the fishing portion of the game
    {
        depth = Mathf.FloorToInt(fishingWorldSpace.position.y);
        depthText.text = "meters " + depth.ToString();
        if(fishingWorldSpace.position.y > yPositionUntilNextSpawn)
        {
            MassSpawnFish(yPositionUntilNextSpawn,yPositionUntilNextSpawn + tileSize);
            yPositionUntilNextSpawn += tileSize;
        }
        // spawnTimer += Time.deltaTime;
        // if(spawnTimer > timeBetweenSpawns)
        // {
        //     spawnCluster();
        //     spawnTimer  = 0;
        // }
    }

    void Update() // every frame
    {
        if(state == GameStates.fishing) // checks if we are fishing
        {
            HandleFishing();
        }

    }
    void FixedUpdate() // every fixed frame
    {
        if(state != GameStates.fishing)
        {
            //HandleBackgrounds(); 
        }
        
    }
    public void MoveBackgrounds(Vector3 amountMoved)
    {
      //  int currentDepthIndex = 0;
        //for(int i = 0; i < depthAreas.Count(); i++)
       // {
              //  if(depthAreas[i] < depth && depthAreas[i] > depthAreas[currentDepthIndex])
                // {
                //    currentDepthIndex = i;
               // }
        //}
        foreach(ParalaxBackground background in backGrounds)
        {
            background.transform.position -= amountMoved * background.movementMagnitude;
            //background.depthIndex = currentDepthIndex;
            // SpriteRenderer renderer = background.GetComponent<SpriteRenderer>();
            // if(background.transform.position.y > renderer.size.y * 2)
            // {
            //     background.transform.position = new Vector3(0,-renderer.size.y * 2);
            // }
            // if(background.transform.position.y < -renderer.size.y * 2)
            // {
            //     background.transform.position = new Vector3(0,renderer.size.y * 2);
            // }

            if(background.transform.position.y > background.transform.localScale.y || background.transform.position.y < -background.transform.localScale.y)
            {
                background.transform.position = new Vector3(background.transform.position.x,0);
            }
            
        }
    }
    void HandleBackgrounds() // moves paralax backgrounds
    {
        
        foreach(ParalaxBackground background in backGrounds)
        {
            Vector2 position = new Vector2(-Camera.main.transform.position.x, fishingWorldSpace.transform.position.y);
            background.transform.position = position / background.movementMagnitude;

            
        }
    }

    // void spawnCluster() //will come back to this later
    // {
    //     float spawnChance = 1;
    //     bool isSpawning = true;
    //     GameObject mainFish = null;
    //     while (isSpawning) // creates clusters of fish
    //     {
    //         if(mainFish == null)
    //         {
    //             mainFish = SpawnFish();
    //         }
    //         else
    //         {
    //             SpawnFish(mainFish);
    //         }
            
    //         spawnChance *= 1 - 0.99f; // spawn chance decreases as more fish are spawned
    //         isSpawning = Random.Range(0f,1f) <= spawnChance; // if spawn chance is lower than random number, stop spawning fish for this cluster
    //     }
    // }

    void MassSpawnFish(float minimumHeight, float maximumHeight) // spawns section of fish
    {
        for(int i = 0 ; i < fishPerTile; i++)
        {
            SpawnFish(minimumHeight,maximumHeight);
        }
    }
    void SpawnFish(float minimumHeight, float maximumHeight) // spawns a single fish
    {
        
        Vector2 randomPosition =  new Vector2(UnityEngine.Random.Range(-fishingXBounds,fishingXBounds), -UnityEngine.Random.Range(minimumHeight,maximumHeight));
         GameObject randomlySelectedFish = SelectEnemyToSpawn(-randomPosition.y);
         GameObject fishInstance = Instantiate(randomlySelectedFish,parent:fishingWorldSpace.transform);
         fishInstance.transform.localPosition = randomPosition;
    }
    // GameObject SpawnFish() // spawns a singular fish. type is based off of depth
    // {
    //     Vector2 randomPosition =  Camera.main.ScreenToWorldPoint(new Vector2(Random.Range(0,Screen.width), 0));
    //     GameObject randomlySelectedFish = fishesToSpawn[Random.Range(0,fishesToSpawn.Count())];
    //     GameObject fishInstance = Instantiate(randomlySelectedFish);
    //     fishInstance.transform.SetParent(fishingWorldSpace.transform);
    //     fishInstance.transform.position = randomPosition;
        
    //     return fishInstance;
    // }
    // GameObject SpawnFish(GameObject mainFish) // spawns a singular fish. type is based off of depth
    // {
    //     mainFish.transform.Rotate(0,0,Random.Range(0,360));
    //     Vector2 randomPosition =  mainFish.transform.position + mainFish.transform.up * Random.Range(-10f,10f);
    //     GameObject randomlySelectedFish = fishesToSpawn[Random.Range(0,fishesToSpawn.Count())];
    //     GameObject fishInstance = Instantiate(randomlySelectedFish);
    //     fishInstance.transform.position = randomPosition;
    //     mainFish.transform.up = Vector2.up;
    //     return fishInstance;
    // }

    // level change functions
    public void BaseToFishing() // changes the level to fishing
    {
        fishingLevel.SetActive(true); // sets the fishing level game object as active
        homeBaseLevel.SetActive(false); // sets the homeBaseLevel game object as in-active. this means that the components of that object and their children are disabled
        depth = 0;
        divingSpeedThisLevel = 1; // sets the diving speed level for this level
        state = GameStates.fishing;
        fishingWorldSpace.position = Vector2.zero;
        yPositionUntilNextSpawn = 0;
        MassSpawnFish(Camera.main.ViewportToWorldPoint(new Vector2(0,1.05f)).y,0 + tileSize);
        yPositionUntilNextSpawn += tileSize;
        
    }

    public void BaseToShop()
    {
        shopLevel.SetActive(true); // sets the shopLevel level game object as active
        homeBaseLevel.SetActive(false); // sets the homeBaseLevel game object as in-active. this means that the components of that object and their children are disabled
        state = GameStates.shopping;
    }

    public void ShopToBase()
    {
        homeBaseLevel.SetActive(true); // sets the homeBase level game object as active
        shopLevel.SetActive(false); // sets the shopLevel game object as in-active. this means that the components of that object and their children are disabled
        state = GameStates.lobby;
    }

    
    public void FishToBase() // changes the level to base
    {
        fishingLevel.SetActive(false); // sets the fishing level game object as active
        homeBaseLevel.SetActive(true); // sets the homeBaseLevel game object as in-active. this means that the components of that object and their children are disabled
        state = GameStates.lobby;

    
    }

    public void BaseToSelling()
    {
        sellingLevel.SetActive(true); 
        homeBaseLevel.SetActive(false); 
        state = GameStates.selling;
    }

    public void SellingToBase()
    {
        sellingLevel.SetActive(false); 
        homeBaseLevel.SetActive(true); 
        state = GameStates.lobby;
    }

    public void AddFishToBucket(Fish fishToAdd) // adds the fish to the bucket list
    {
        StartCoroutine(ShakeBucket());
        fishInBucket.Add(fishToAdd); // adds the fish game object to the list of caught fish. 
        priceOfBucketWhenSold += fishToAdd.bounty;
        UpdateBucketUI();
        if(fishInBucket.Count >= Player.instance.GetStat("Bucket Capacity").statFloat)
        {
            FishToBase();
        }
    }

    void UpdateBucketUI() // updates the bucket ui text
    {
        OnBucketUpdate?.Invoke(fishInBucket.Count);
    }

    public void MoveGameWorldWithArrow(float amountToMove) // moves the world with the player. basically the player doesnt actually move the world does
    {
        fishingWorldSpace.transform.position -= new Vector3(0,amountToMove);

    }

    IEnumerator ShakeBucket() // bucket shaking animation
    {
        bucketImage.transform.rotation = Quaternion.Euler(0,0,60 * (UnityEngine.Random.Range(-1,2) == 1 ? 1 : -1));
        while(bucketImage.transform.eulerAngles.z < -1 ||  bucketImage.transform.eulerAngles.z > 1 )
        {
            bucketImage.transform.up = Vector3.Lerp(bucketImage.transform.up,Vector3.up, Time.deltaTime * 3);
            yield return null;
        }
    }

    GameObject SelectEnemyToSpawn(float position) // uses depth and spawning weight to decide which enemy spawns
    {
        float randomWeight = UnityEngine.Random.Range(0,GetTotalWeightAtDepth(position));
        float weightSum = 0;
        foreach(GameObject fish in fishesToSpawn)
        {
            Fish fishScript = fish.GetComponent<Fish>();
            if(fishScript.spawnDepthRange.x < position &&  fishScript.spawnDepthRange.y > position)
            {
                weightSum += fishScript.spawnWeight;
                if(randomWeight <= weightSum)
                {
                    return fish;
                }
            }
        }
        return null;
    }

    float GetTotalWeightAtDepth(float position) // gets the total weight of the possible fish to spawn
    {
        float totalWeight = 0;
        foreach(GameObject fish in fishesToSpawn)
        {
            Fish fishScript = fish.GetComponent<Fish>();
            if(fishScript.spawnDepthRange.x < position &&  fishScript.spawnDepthRange.y > position)
            {
                totalWeight += fishScript.spawnWeight;
            }
        }

        return totalWeight;
    }

    public void SellFish()
    {
        for(int i = 0; i < fishInBucket.Count; i++)
        {
            Destroy(fishInBucket[i]);
        }
        fishInBucket.Clear();
        Player.instance.money += priceOfBucketWhenSold;
        priceOfBucketWhenSold = 0;
        UpdateBucketUI();
        UpdateMoney();
        
    }

    public void UpdateMoney()
    {
        OnMoneyUpdate.Invoke();
    }


}
