using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.InfiniteRunnerEngine;
using MoreMountains.Tools;

public class SpawnerManager : MonoBehaviour
{

    // Handles for the spawners that we want to manage
    public Spawner skyMineSpawner;
    public Spawner maizeSpawner;
    protected Vector2 _maizeSpwnPos;
    protected MMMultipleObjectPoolerObject _maizeObjectPoolerObj;
    protected MMMultipleObjectPooler _maizeObjectPooler;

    // Start is called before the first frame update
    void Start()
    {
        _maizeObjectPooler = maizeSpawner.gameObject.GetComponent(typeof(MMMultipleObjectPooler)) as MMMultipleObjectPooler;
    
        foreach (MMMultipleObjectPoolerObject item in _maizeObjectPooler.Pool)
        {
            Debug.Log(item.GameObjectToPool);

        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
