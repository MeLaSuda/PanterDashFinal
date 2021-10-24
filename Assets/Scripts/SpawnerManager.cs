using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.InfiniteRunnerEngine;
using MoreMountains.Tools;

public class SpawnerManager : MonoBehaviour  , MMEventListener<MMGameEvent>
{

    // Handles for the spawners that we want to manage
    // Maize
    public Spawner maizeSpawner;
    
    // Start is called before the first frame update
    void Start()
    {
        if (maizeSpawner == null)
            return;
        //__StartCoroutine("MoveMaizeToRandPos");
    }

    public virtual void OnSpawnPoolComplete()
    {
        maizeSpawner.Spawning = false;
        StartCoroutine("MoveRandYPos");
    }

    public virtual void OnMMEvent(MMGameEvent gameEvent)
    {
        if (gameEvent.EventName == "SpawnPoolComplete")
        {
            OnSpawnPoolComplete();
        }

    }
            
    protected virtual void OnEnable()
    {
        this.MMEventStartListening<MMGameEvent>();
    }

    protected virtual void OnDisable()
    {
        this.MMEventStopListening<MMGameEvent>();
    }



    IEnumerator MoveRandYPos()
    {
            yield return new WaitForSeconds(10);
            var _newMaizePos = Random.Range(0, 9);
            Debug.Log("Moving stuff to random position on Y (" + _newMaizePos + ")");
            maizeSpawner.transform.position = new Vector3(maizeSpawner.transform.position.x, _newMaizePos, maizeSpawner.transform.position.z);
            maizeSpawner.Spawning = !maizeSpawner.Spawning;
        
    }
}
