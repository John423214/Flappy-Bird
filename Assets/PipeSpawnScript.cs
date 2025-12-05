using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject pipe;
    private float timer =0 ;
    public float spawnRate = 2;
    public float heightOffset = 10;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        

        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            float lowestpoint = transform.position.y - heightOffset;
            float highestpoint = transform.position.y + heightOffset;

            Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestpoint, highestpoint), 0), transform.rotation);
            timer = 0;
        }
    }
}
