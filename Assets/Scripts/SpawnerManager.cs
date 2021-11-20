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
    protected MMMultipleObjectPooler[] _objectPoolersList;
    protected List<GameObject> _waitingPoolObjects;
    protected int _daysPassed = 0;
    void Start()
    {
        _objectPoolersList = FindObjectsOfType (typeof(MMMultipleObjectPooler)) as MMMultipleObjectPooler[];
        _waitingPoolObjects = new List<GameObject>();
        GetWaitingPoolGameObjects();
    }
    
    protected virtual void GetWaitingPoolGameObjects()
    {
        foreach (MMMultipleObjectPooler pooler in _objectPoolersList)
        {
            _waitingPoolObjects.Add(pooler.GetWaitingPoolObject());
        }
    }
    
    public virtual void DisableMaizeSpawner()
    {
        foreach (MMMultipleObjectPooler pooler in _objectPoolersList)
        {
            pooler.ResetCurrentIndex();
            pooler.EnableObjects ("maize", false);
        }
    }

    public virtual void EnableMaizeSpawner()
    {
        // Randomly select which Pool object to turn on next
        int r = Random.Range(0, _objectPoolersList.Length);
        for (int i = 0; i < _objectPoolersList.Length; i++)
        {
            if (i == r)
            {
                _objectPoolersList[i].ResetCurrentIndex();
                _objectPoolersList[i].EnableObjects("maize", true);
            }
        }
    }

    public virtual void ResetCounters()
    {
        foreach (MMMultipleObjectPooler pooler in _objectPoolersList)
        {
            pooler.ResetCurrentIndex ();
        }
    }


    public virtual void SpawnerTimeEvent()
    {
        Debug.Log("5 seconds passed");
    }

    public virtual void AmountOfPointsCollected()
    {
        Debug.Log("Multiple of 20 points collected");
        DisableMaizeSpawner();
        StartCoroutine("PauseMaize");
    }
    public virtual void OnDayCompleted()
    {
        _daysPassed = _daysPassed + 1;
        Debug.Log("DAY: " + _daysPassed);
    }
    public virtual void OnMMEvent(MMGameEvent gameEvent)
    {
        if (gameEvent.EventName == "DayCompleted")
        {
            OnDayCompleted();
        }
        else if (gameEvent.EventName == "FiftyPointsCollected")
        {
            AmountOfPointsCollected();
        }
        else if (gameEvent.EventName == "SpawnerTimeEvent")
        {
            SpawnerTimeEvent();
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
