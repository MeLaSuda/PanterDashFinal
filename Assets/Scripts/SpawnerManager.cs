using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.InfiniteRunnerEngine;
using MoreMountains.Tools;

public class SpawnerManager : MonoBehaviour
{

    // Handles for the spawners that we want to manage
    public Spawner skyMineSpawner;
    // Maize
    public Spawner maizeSpawner;
    protected MMMultipleObjectPooler _maizeObjectPooler;
    protected int _newMaizePos;
    protected bool _firstMove;

    // Start is called before the first frame update
    void Start()
    {
        _firstMove = true;
        _maizeObjectPooler = maizeSpawner.gameObject.GetComponent(typeof(MMMultipleObjectPooler)) as MMMultipleObjectPooler;
        StartCoroutine("MoveMaizeToRandPos");
    }

    // Update is called once per frame
    void Update()
    {
    }

    IEnumerator MoveMaizeToRandPos()
    {
        while(true)
        {
            if(_firstMove)
            {
                _firstMove = false;
                yield return new WaitForSeconds(10);
            }
            else
            {
                _newMaizePos = Random.Range(0,9);
                //Debug.Log("Moving stuff to random position on Y (" + _newMaizePos + ")");
                maizeSpawner.transform.position = new Vector3(maizeSpawner.transform.position.x ,  _newMaizePos, maizeSpawner.transform.position.z);
                maizeSpawner.Spawning = !maizeSpawner.Spawning;
                yield return new WaitForSeconds(10);
            }
        }
    }
    
}
