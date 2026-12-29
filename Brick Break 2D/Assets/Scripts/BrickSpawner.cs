using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrickSpawner : MonoBehaviour
{
    public static BrickSpawner instance;

    [SerializeField] GameObject[] brickType;
    [SerializeField] int rows;
    [SerializeField] float startX;
    [SerializeField] float startY;

    [SerializeField] float xDis;
    [SerializeField] float yDis;

    public List<GameObject> spawnedBricks;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }
    void Start()
    {
        //SpawnBricks();
    }

    public void SpawnBricks()
    {
        for(int i=0;i<rows;i++)
        {
            for (float y = -startX; y<=startX; y+=xDis)
            {
                int rnd = Random.Range(0, brickType.Length);
                Debug.Log(rnd);

                spawnedBricks.Add(Instantiate(brickType[rnd], new Vector2(y, startY - (i * yDis)), Quaternion.identity));
            }
        }
    }

    public void DestroyAllBricks()
    {
        for(int i=0;i<spawnedBricks.Count;i++)
        {
            Destroy(spawnedBricks[i]);
        }
    }
}
