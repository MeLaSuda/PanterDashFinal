using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.InfiniteRunnerEngine;
using MoreMountains.Tools;

public class SpawnerManager : MonoBehaviour  , MMEventListener<MMGameEvent>
{
    // Handles for the spawners that we want to manage
    // Maize
    public List<Spawner> maizeSpawners;
    public List<Spawner> mineSpawners;
    protected MMMultipleObjectPooler[] _objectPoolersList;
    protected List<GameObject> _waitingPoolObjects;
    protected int _daysPassed = 0;
    void Start()
    {
        _objectPoolersList = FindObjectsOfType (typeof(MMMultipleObjectPooler)) as MMMultipleObjectPooler[];
        _waitingPoolObjects = new List<GameObject>();
        GetWaitingPoolGameObjects();
    }

    void Update()
    {
        
    }
    protected virtual void GetWaitingPoolGameObjects()
    {
        foreach (MMMultipleObjectPooler pooler in _objectPoolersList)
        {
            _waitingPoolObjects.Add(pooler.GetWaitingPoolObject());
        }
    }
    
    public virtual void DisableMaizeSpawners()
    {
        foreach (Spawner s in maizeSpawners)
        {
            s.Spawning = false;
        }
    }

    public virtual void EnableMaizeSpawner()
    {
        // Randomly select which Spawner object to turn on next
        int r = Random.Range(0, maizeSpawners.Count);
        for (int i = 0; i < maizeSpawners.Count; i++)
        {
            if (i == r)
            {
                maizeSpawners[i].Spawning = true;
            }
        }
    }


    protected void SetAllPoolableObjectsInActive()
    {
        for(int i = 0 ; i < _objectPoolersList.Length; i++)
        {
            Debug.Log(_objectPoolersList[i].name);
        }
        ResetCounters();
    }
    
    public virtual void ResetCounters()
    {
        foreach (MMMultipleObjectPooler pooler in _objectPoolersList)
        {
            pooler.ResetCurrentIndex ();
        }
    }

/// <summary>
/// These are all of the Events that the Spawn Manager can use 
/// </summary>
    // Time Event
    public virtual void SpawnerTimeEvent()
    {
        //Debug.Log("Spawner Time Event Fired.");
        EnableMaizeSpawner();
    }
    // Amount of points collected event
    public virtual void AmountOfPointsCollectedEvent()
    {
        //Debug.Log("Amount of Points Collected Event Fired.");
    }
    
    // A day has passed event
    public virtual void OnDayCompletedEvent()
    {
        //Debug.Log("On Day Completed Event Fired.");
        _daysPassed = _daysPassed + 1;
    }
    
    /// <summary>
    ///  The Event Listener
    /// </summary>
    /// <param name="gameEvent"></param>
    public virtual void OnMMEvent(MMGameEvent gameEvent)
    {
        if (gameEvent.EventName == "OnDayCompletedEvent")
        {
            OnDayCompletedEvent();
        }
        else if (gameEvent.EventName == "AmountOfPointsCollectedEvent")
        {
            AmountOfPointsCollectedEvent();
        }
        else if (gameEvent.EventName == "SpawnerTimeEvent")
        {
            SpawnerTimeEvent();
        }
        else if (gameEvent.EventName == "GhostModeInitiated")
        {
            SetAllPoolableObjectsInActive();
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



    IEnumerator PauseMaize()
    {
        for (;;)
        {
            // Pick a random value to wait before generating maize
            var randtime = Random.Range(10, 20);
            yield return new WaitForSeconds(randtime);
            Debug.Log("Pause Maize production for 10 seconds");
            EnableMaizeSpawner();
        }

    }
}
