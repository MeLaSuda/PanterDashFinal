using System.Collections;
using System.Collections.Generic;
using MoreMountains.Tools;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class TriggerTimeEventUtil : MonoBehaviour
{
    public float amountToWait;

    
    public enum ActionToTake {ActivateDeactivate, SomethingElse};

    public ActionToTake action;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine("TriggerTimeEvent");
    }

    IEnumerator TriggerTimeEvent()
    {
        for (;;)
        {
            // Pick a random value to wait before generating maize
            yield return new WaitForSeconds(amountToWait);
            MMEventManager.TriggerEvent(new MMGameEvent("SpawnerTimeEvent"));
        }
    }
}
