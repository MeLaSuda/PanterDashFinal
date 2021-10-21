using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.Tools;

namespace MoreMountains.InfiniteRunnerEngine
{
    public class MaizeSpawner : DistanceSpawner
    {
            private Transform newPosition;

            protected override void Update()
            {
                base.Update();
            }

            protected override void CheckSpawn()
            {
                // if we've set our distance spawner to only spawn when the game's in progress :
                if (OnlySpawnWhileGameInProgress)
                {
                    if (GameManager.Instance.Status != GameManager.GameStatus.GameInProgress)
                    {
                        _lastSpawnedTransform = null;
                        return ;
                    }
                }

                // if we haven't spawned anything yet, or if the last spawned transform is inactive, we reset to first spawn.
                if ((_lastSpawnedTransform== null) || (!_lastSpawnedTransform.gameObject.activeInHierarchy))
                {
                    DistanceSpawn(transform.position + MMMaths.RandomVector3(MinimumGap,MaximumGap));
                    return;
                }

                // if the last spawned object is far ahead enough, we spawn a new object
                if (transform.InverseTransformPoint(_lastSpawnedTransform.position).x < -_nextSpawnDistance )
                {
                    Vector3 spawnPosition = transform.position;
                    DistanceSpawn(spawnPosition);	
                    
                }            
            }

            protected override void DistanceSpawn(Vector3 spawnPosition)
            {
                base.DistanceSpawn(spawnPosition);
                
            }
    }
}