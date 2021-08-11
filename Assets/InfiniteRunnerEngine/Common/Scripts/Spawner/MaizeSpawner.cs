using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.Tools;

namespace MoreMountains.InfiniteRunnerEngine
{	
    
    public class MaizeSpawner : DistanceSpawner
    {
        protected virtual void Start () 
        {
            /// we get the object pooler component
            _objectPooler = GetComponent<MMObjectPooler> ();

        }

        protected virtual void CheckForNextPoolObject()
        {
            if (_objectPooler.PoolSizeReached())
            {
                Debug.Log("Pool Size Reached");
                transform.position = new Vector3(transform.position.x, Random.Range(0f, 8.0f), transform.position.z);

            }
            
        }
        
        /// <summary>
        /// Triggered every frame
        /// </summary>
        protected virtual void Update () 
        {
            CheckForNextPoolObject();
        }
    }
}