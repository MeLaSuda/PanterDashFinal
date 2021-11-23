using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine;
using System.Collections;
using MoreMountains.Tools;


public class WarningIcon : MonoBehaviour
{
    ///
    /// A simple class that fires on spawn so that it warns the player.
    ///

    public GameObject warningIcon;

    protected MMPoolableObject poolObj;
    private void Start()
    {
        GameObject w = Instantiate(warningIcon,
            new Vector3(warningIcon.transform.position.x, transform.position.y, 0.0f), Quaternion.identity);
    }

    
}
