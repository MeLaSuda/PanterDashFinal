using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.InfiniteRunnerEngine;
using MoreMountains.Tools;

public class SpawnerManager : MonoBehaviour  , MMEventListener<MMGameEvent>
{

    [InspectorButtonAttribute("DisableMaize")]
    public bool DisableMaizeBtn;
    [InspectorButtonAttribute("EnableMaize")]
    public bool EnablMaizeBtn;
    [InspectorButtonAttribute("ResetCounters")]
    public bool ResetCountersBtn;
    
    // Handles for the spawners that we want to manage
    // Maize
    public Spawner bottomSpawner;
    protected MMMultipleObjectPooler[] _objectPoolersList;

    protected int _daysPassed = 0;
    void Start()
    {
        if (bottomSpawner == null)
            return;
        _objectPoolersList = FindObjectsOfType (typeof(MMMultipleObjectPooler)) as MMMultipleObjectPooler[];
    }
    
    public virtual void DisableMaize()
    {
        foreach (MMMultipleObjectPooler pooler in _objectPoolersList)
        {
            pooler.EnableObjects ("maize", false);
        }
    }

    public virtual void EnableMaize()
    {
        foreach (MMMultipleObjectPooler pooler in _objectPoolersList)
        {
            pooler.EnableObjects ("maize", true);
        }
    }

    public virtual void ResetCounters()
    {
        foreach (MMMultipleObjectPooler pooler in _objectPoolersList)
        {
            pooler.ResetCurrentIndex ();
        }
    }


    public virtual void OnSpawnPoolComplete()
    {
        //__bottomSpawner.Spawning = false;
    }

    public virtual void FiftyPointsCollected()
    {
        //Debug.Log("50 points collected");
        DisableMaize();
    }
    public virtual void OnDayCompleted()
    {
        _daysPassed = _daysPassed + 1;
        Debug.Log("DAY: " + _daysPassed);
    }
    public virtual void OnMMEvent(MMGameEvent gameEvent)
    {
        if (gameEvent.EventName == "SpawnPoolComplete")
        {
            OnSpawnPoolComplete();
        }
        else if (gameEvent.EventName == "DayCompleted")
        {
            OnDayCompleted();
        }
        else if (gameEvent.EventName == "FiftyPointsCollected")
        {
            FiftyPointsCollected();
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
