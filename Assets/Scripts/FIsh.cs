
using UnityEngine;

public class Fish : MonoBehaviour
{
    private Rigidbody2D rb;
    Vector3 destination;
    [SerializeField] float movementSpeed;
    float randomMovementSpeed = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        destination = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 moveDirection = (destination - transform.position).normalized;

        rb.linearVelocity =  Vector2.Lerp(rb.linearVelocity, moveDirection * movementSpeed,Time.deltaTime * 2);
        transform.right = Vector2.Lerp(transform.right, moveDirection,Time.deltaTime);
        if(Vector2.Dot(transform.right, Vector2.right) > 0)
        {
            transform.localScale = new Vector3(1,1,1);
        }
        else
        {
            transform.localScale = new Vector3(1,1,-1);
        }
        if(Vector2.Distance(transform.position, destination) < 0.1f)
        {
            PickDestination();
        }
    }

    void PickDestination()
    {
        Vector2 previousUp = transform.up;
        transform.Rotate(0,0,Random.Range(-270,270));
        destination = transform.position + transform.up * Random.Range(5,15);
        transform.up = previousUp;
    }



    //TODO 
    //ADD DIFFERENT FISH BEHAVIOURS (SOME ARE FAST AND SPERATIC)
}
