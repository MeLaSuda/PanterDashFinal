using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.InfiniteRunnerEngine;
using MoreMountains.Tools;

public class SpawnerManager : MonoBehaviour  , MMEventListener<MMGameEvent>
{

    // Handles for the spawners that we want to manage
    // Maize
    public Spawner bottomSpawner;
    protected MMMultipleObjectPooler[] _objectPoolersList;

    // Start is called before the first frame update
    void Start()
    {
        if (bottomSpawner == null)
            return;
        _objectPoolersList = FindObjectsOfType (typeof(MMMultipleObjectPooler)) as MMMultipleObjectPooler[];
    }

    public virtual void OnSpawnPoolComplete()
    {
        //__bottomSpawner.Spawning = false;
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
            bottomSpawner.transform.position = new Vector3(bottomSpawner.transform.position.x, _newMaizePos, bottomSpawner.transform.position.z);
            bottomSpawner.Spawning = !bottomSpawner.Spawning;
        
    }
}
