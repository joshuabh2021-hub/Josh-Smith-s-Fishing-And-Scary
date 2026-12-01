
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
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRendererChild = transform.GetChild(0).GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        PickDestination();
        transform.right = (destination.transform.position - transform.position ).normalized;
    }

    // Update is called once per frame
    void Update()
    {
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
    void HandleMovement(Vector3 moveDirection)
    {
        rb.linearVelocity =  Vector2.Lerp(rb.linearVelocity, moveDirection * movementSpeed,Time.deltaTime * 5);
        if(Vector2.Distance(transform.position, destination.transform.position) < 0.1f)
        {
            Destroy(destination);
            PickDestination();
        }
    }

    void HandleOrientation(Vector3 moveDirection)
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

    void PickDestination()
    {
        Vector2 previousUp = transform.up;
        transform.Rotate(0,0,Random.Range(-45,45));
        destination = new GameObject();
        destination.transform.position = transform.position + transform.up * Random.Range(0,5);
        destination.transform.parent = transform.parent;
        transform.up = previousUp;
    }

    void OnDisable()
    {
        Destroy(gameObject);
    }

    void OnBecameInvisible()
    {
        isVisible = false;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void OnBecameVisible()
    {
        isVisible = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
    }

    public void TakeDamage(int damage)
    {
        if(damageTimer > damageCooldown)
        {
            damageTimer = 0;
            health -= damage;
            spriteRendererChild.color = Color.red;
            if(health <= 0)
            {
                CatchFish();
            }
        }
    }

    void CatchFish()
    {
        GameManager.instance.AddFishToBucket(this);
        gameObject.SetActive(false);
    }

    void HandleColor()
    {
        spriteRendererChild.color = Color.Lerp(spriteRendererChild.color, Color.white, Time.deltaTime * 3);
    }

    //TODO 
    //ADD DIFFERENT FISH BEHAVIOURS (SOME ARE FAST AND SPERATIC)
}
