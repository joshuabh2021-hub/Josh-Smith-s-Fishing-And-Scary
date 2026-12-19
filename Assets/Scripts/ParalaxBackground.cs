using System;
using System.Linq;
using UnityEngine;

public class ParalaxBackground : MonoBehaviour
{
    [SerializeField]public float movementMagnitude = 1; // the magnitude in which the background moves with the camera/player

    //[SerializeField] SpriteRenderer[] depthSprites;

    public enum gameAreas 
    {
        surface,
        sewers,
        lava,
        voidZone
    }

    public gameAreas area;
    

    SpriteRenderer renderer;

    Color startingColor;

    public bool isBackground;

    //public int depthIndex = 0;

    void Start()
    {
        renderer = GetComponent<SpriteRenderer>();
        startingColor = renderer.color;
    }

    void Update()
    {
        float minDepth = 0, maxDepth = 0;
        switch (area)
        {
            case gameAreas.surface:
                minDepth = 0;
                maxDepth = 100;
                break;
            case gameAreas.sewers:
                minDepth = 100;
                maxDepth = 250;
                break;
            case gameAreas.lava:
                minDepth = 250;
                maxDepth = 500;
                break;
            case gameAreas.voidZone:
                minDepth = 500;
                maxDepth = float.PositiveInfinity;
                break;
        }
            
        if (GameManager.instance.depth > maxDepth || GameManager.instance.depth < minDepth && !isBackground)
        {
            renderer.color = Color.Lerp(renderer.color,Color.clear, Time.deltaTime * 2);
        }
        else
        {
            renderer.color = Color.Lerp(renderer.color,startingColor, Time.deltaTime * 2);
        }
    }

}
