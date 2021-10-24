using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.Tools;

namespace MoreMountains.InfiniteRunnerEngine
{
    public class MaizeSpawner : DistanceSpawner
    {
            private Transform newPosition;

            protected override void Start () 
            {
                /// we get the object pooler component
                _objectPooler = GetComponent<MMObjectPooler> ();
            }       
            protected override void Update()
            {
                base.Update();
            }
            

    }
}