using UnityEngine;

public class RandomMove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // State variables for components.
    private Transform tf;
    private SpriteRenderer theRenderer;

    // Set up basic paremeters.
    public float MinX = -3.0f;
    public float MaxX = 3.0f;
    public float MinY = -3.0f;
    public float MaxY = 3.0f;
    public Color spriteColor;

    void Start()
    {
        tf = GetComponent<Transform>(); 
        theRenderer = GetComponent<SpriteRenderer>();
        spriteColor.a = 1.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKeyDown)
        {
            float RandomX = Random.Range(MinX, MaxX);
            float RandomY = Random.Range(MinY, MaxY);

            tf.position = new Vector3(RandomX, RandomY, 0.0f);

            spriteColor.r = Random.Range(0.0f, 1.0f);
            spriteColor.g = Random.Range(0.0f, 1.0f);
            spriteColor.b = Random.Range(0.0f, 1.0f);

            if (theRenderer != null)
            {
                theRenderer.color = spriteColor;
            }
        }
    }
}
