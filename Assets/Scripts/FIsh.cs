
using UnityEngine;

public class Fish : MonoBehaviour
{
    private Rigidbody2D rb;
    GameObject destination;
    [SerializeField] float movementSpeed;
    float randomMovementSpeed = 0;

    bool isVisible = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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

        rb.linearVelocity =  Vector2.Lerp(rb.linearVelocity, moveDirection * movementSpeed,Time.deltaTime * 5);
        transform.right = Vector2.Lerp(transform.right, moveDirection,Time.deltaTime * 5);
        if(Vector2.Dot(transform.right, Vector2.right) > 0)
        {
            transform.GetChild(0).localScale = new Vector3(1,1,1);
        }
        else
        {
            transform.GetChild(0).localScale = new Vector3(1,-1,1);
        }
        if(Vector2.Distance(transform.position, destination.transform.position) < 0.1f)
        {
            Destroy(destination);
            PickDestination();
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

    //TODO 
    //ADD DIFFERENT FISH BEHAVIOURS (SOME ARE FAST AND SPERATIC)
}
