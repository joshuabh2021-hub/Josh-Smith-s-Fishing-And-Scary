using System.Collections.Generic;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Unity.Mathematics;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject homeBaseLevel;
    [SerializeField] private GameObject fishingLevel;
    [SerializeField] private Rigidbody2D fishingWorldSpace;
    [SerializeField] private GameObject preppingLevel;
    public static GameManager instance;

    float tileSize = 100;
    int fishPerTile = 100;

    public float divingSpeedThisLevel; // the speed in which the background and the fish move during fishing

    private List<Fish> caughtFish = new List<Fish>();


    private int depth = 0; 
    [SerializeField] private GameObject[] fishesToSpawn;

    [SerializeField] private ParalaxBackground[] backGrounds;
    [SerializeField] private float timeBetweenSpawns = 5;
    float spawnTimer = 0;

    float yPositionUntilNextSpawn = 0;

    [SerializeField] private TextMeshProUGUI depthText;


    public Image bucketImage;
    [SerializeField] private TextMeshProUGUI bucketText;

    private enum GameStates
    {
        mainMenu,
        lobby,
        fishing,
        prepping
    }

    private GameStates state = GameStates.lobby;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
        MassSpawnFish(Camera.main.ViewportToWorldPoint(new Vector2(0,1.25f)).y,0 + tileSize);
        yPositionUntilNextSpawn += tileSize;
    }

    public void HandleFishing()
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

    void Update()
    {
        if(state == GameStates.fishing)
        {
            HandleFishing();
        }

    }
    void FixedUpdate()
    {
        HandleBackgrounds();
    }

    void HandleBackgrounds()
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

    void MassSpawnFish(float minimumHeight, float maximumHeight)
    {
        Debug.Log("mass spawning");
        for(int i = 0 ; i < fishPerTile; i++)
        {
            Debug.Log("mass spawning");
            SpawnFish(minimumHeight,maximumHeight);
        }
    }
    void SpawnFish(float minimumHeight, float maximumHeight)
    {
        
        Vector2 randomPosition =  new Vector2(UnityEngine.Random.Range(-10,10), -UnityEngine.Random.Range(minimumHeight,maximumHeight));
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

    public void BaseToFishing()
    {
        fishingLevel.SetActive(true); // sets the fishing level game object as active
        homeBaseLevel.SetActive(false); // sets the homeBaseLevel game object as in-active. this means that the components of that object and their children are disabled
        depth = 0;
        divingSpeedThisLevel = 1; // sets the diving speed level for this level
        state = GameStates.fishing;
    }

    public void FishToBase()
    {
        fishingLevel.SetActive(false); // sets the fishing level game object as active
        homeBaseLevel.SetActive(true); // sets the homeBaseLevel game object as in-active. this means that the components of that object and their children are disabled
        state = GameStates.lobby;
        fishingWorldSpace.position = Vector2.zero;
    }

    public void AddFishToBucket(Fish fishToAdd)
    {
        StartCoroutine(ShakeBucket());
        caughtFish.Add(fishToAdd); // adds the fish game object to the list of caught fish. 
        UpdateBucketText();
    }

    void UpdateBucketText()
    {
        bucketText.text = caughtFish.Count.ToString() + "/10";
    }

    public void MoveGameWorldWithArrow(float amountToMove)
    {
        fishingWorldSpace.transform.position -= new Vector3(0,amountToMove);

    }

    IEnumerator ShakeBucket()
    {
        bucketImage.transform.rotation = Quaternion.Euler(0,0,60 * (UnityEngine.Random.Range(-1,2) == 1 ? 1 : -1));
        while((bucketImage.transform.eulerAngles.z < -1 ||  bucketImage.transform.eulerAngles.z > 1) )
        {
            bucketImage.transform.up = Vector3.Lerp(bucketImage.transform.up,Vector3.up, Time.deltaTime * 3);
            yield return null;
        }
    }

    GameObject SelectEnemyToSpawn(float position)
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

    float GetTotalWeightAtDepth(float position)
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


}
