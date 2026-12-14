using TMPro;
using UnityEngine;

public class BucketTextElement : MonoBehaviour
{

    TextMeshProUGUI bucketText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.OnBucketUpdate += UpdateBucketText;
        bucketText = GetComponent<TextMeshProUGUI>();
        UpdateBucketText(0);
    }

    void UpdateBucketText(int numberOfFishInBucket)
    {
        bucketText.text = numberOfFishInBucket.ToString() + "/" + Player.instance.GetStat("Bucket Capacity").statFloat.ToString();
    }

    void OnDestroy()
    {
        GameManager.OnBucketUpdate -= UpdateBucketText;
    }


}
