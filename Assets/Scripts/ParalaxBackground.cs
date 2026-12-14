using System.Linq;
using UnityEngine;

public class ParalaxBackground : MonoBehaviour
{
    [SerializeField]public float movementMagnitude = 1; // the magnitude in which the background moves with the camera/player

    //[SerializeField] SpriteRenderer[] depthSprites;

    [SerializeField] private float maxDepth;

    SpriteRenderer renderer;

    //public int depthIndex = 0;

    void Start()
    {
        renderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (GameManager.instance.depth > maxDepth)
        {
            renderer.color = Color.Lerp(renderer.color,Color.clear, Time.deltaTime * 2);
        }
        else
        {
            renderer.color = Color.Lerp(renderer.color,Color.white, Time.deltaTime * 2);
        }
    }

}
