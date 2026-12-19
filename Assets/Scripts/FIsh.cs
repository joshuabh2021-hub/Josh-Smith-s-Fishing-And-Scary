
using System;
using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Fish : MonoBehaviour
{
    private Rigidbody2D rb;
    GameObject destination;
    [SerializeField] float movementSpeed;
    float randomMovementSpeed = 0;

    bool isVisible = false;

    [SerializeField] private float health = 1;

    [SerializeField] private float damageCooldown = 1;
    private float damageTimer = 0;

    private SpriteRenderer spriteRendererChild;

    private bool caught = false;

    float easingSpeed = 1;
    
    [SerializeField] public Vector2 spawnDepthRange;
    [SerializeField] public float spawnWeight;

    public int bounty;

    [SerializeField] private AudioClip hitSoundEffect;
    private AudioSource audioSource;
    
    [SerializeField] private AudioClip deathSoundEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRendererChild = transform.GetChild(0).GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        PickDestination();
        transform.right = (destination.transform.position - transform.position ).normalized;
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update() // updates every frame
    {
        if (caught)
        {
            
            return;
        }
        if (!isVisible)
        {
            return;
        }
        Vector3 moveDirection = (destination.transform.position - transform.position).normalized;
        HandleOrientation(moveDirection);
        HandleMovement(moveDirection);
        HandleColor();
        damageTimer += Time.deltaTime;
    }
    void HandleMovement(Vector3 moveDirection) // Handles fish movement
    {
        rb.linearVelocity =  Vector2.Lerp(rb.linearVelocity, moveDirection * movementSpeed,Time.deltaTime * 5);
        if(Vector2.Distance(transform.position, destination.transform.position) < 0.1f)
        {
            Destroy(destination);
            PickDestination();
        }
    }

    void HandleOrientation(Vector3 moveDirection) //Handles the fish's orientation
    {
        transform.right = Vector2.Lerp(transform.right, moveDirection,Time.deltaTime * 5);
        if(Vector2.Dot(transform.right, Vector2.right) > 0)
        {
            spriteRendererChild.transform.localScale = new Vector3(1,1,1);
        }
        else
        {
            spriteRendererChild.transform.localScale = new Vector3(1,-1,1);
        }
    }

    void PickDestination()//picks a new destination for the fish to move to
    {

        Vector2 previousUp = transform.up;

        do
        {
            transform.Rotate(0,0,UnityEngine.Random.Range(-45,45));
            destination = new GameObject();
            destination.transform.position = transform.position + transform.up * UnityEngine.Random.Range(0,5);
            destination.transform.parent = transform.parent;
            
        } while(destination.transform.position.x > GameManager.instance.fishingXBounds || destination.transform.position.x < -GameManager.instance.fishingXBounds);
        transform.up = previousUp;
    }

    void OnDisable()//when the fish is disabled
    {
        Destroy(gameObject);
    }

    void OnBecameInvisible()//when the fish is not visible
    {
        isVisible = false;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void OnBecameVisible() // when the fish is visible
    {
        isVisible = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
    }

    public void TakeDamage(int damage) // fish takes damage
    {
        if(damageTimer > damageCooldown)
        {
            damageTimer = 0;
            health -= damage;
            spriteRendererChild.color = Color.red;
            if(health <= 0)
            {
                caught = true;
                rb.simulated = false;
                transform.parent = transform.parent.parent;
                audioSource.pitch = UnityEngine.Random.Range(1f,1.5f);
                audioSource.PlayOneShot(hitSoundEffect);
                StartCoroutine(MoveToBucket());
            }
            else
            {
                audioSource.pitch = UnityEngine.Random.Range(0.5f,0.6f);
                audioSource.PlayOneShot(hitSoundEffect);
            }
        }
    }

    void CatchFish() // adds fish to bucket 
    {
        GameManager.instance.AddFishToBucket(this);
        gameObject.SetActive(false);
    }

    void HandleColor() // handles fish's color
    {
        spriteRendererChild.color = Color.Lerp(spriteRendererChild.color, Color.white, Time.deltaTime * 3);
    }

    void OnDestroy() // when the fish is destoryed
    {
        Destroy(destination);
    }

    float EaseInCircle(float x) // easing function (mathy stuff i dont get either)
    {
        return 1 - math.sqrt(1 - math.pow(x, 2));
    }


    IEnumerator MoveToBucket() // fish moving to bucket animation
    {
        float progress = 0; // the animations progress (0-1)
        float easingfloat = 0; // the progress of animation with easing
        Vector3 targetLocation = Camera.main.ScreenToWorldPoint(GameManager.instance.bucketImage.transform.position); // the location in which the fish is to move to (bucket)
        Vector3 currentPosition = transform.position; // the start position of the animation
        Vector3 baseScale = transform.localScale; // the start scale of the animation
        float timeScale = 3; //
        float rotationSpeed = 5;
        while(Vector2.Distance(transform.position, targetLocation) > 0.1f && progress < 1)
        {
            targetLocation = Camera.main.ScreenToWorldPoint(GameManager.instance.bucketImage.transform.position);
            
            transform.position = currentPosition + (targetLocation - currentPosition) * easingfloat ;
            transform.localScale = baseScale - (baseScale * easingfloat * timeScale);
            transform.Rotate(0,0,rotationSpeed * easingfloat);
            progress += Time.deltaTime * timeScale;
            easingfloat = EaseInCircle(progress);
            yield return null;
        }

        CatchFish();

    }

    void OnEnable()
    {
        transform.localScale *= UnityEngine.Random.Range(0.5f,1.5f);
    }
    //TODO 
    //ADD DIFFERENT FISH BEHAVIOURS (SOME ARE FAST AND SPERATIC)
}
