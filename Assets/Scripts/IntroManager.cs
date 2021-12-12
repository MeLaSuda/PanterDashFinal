using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Playables;

public class IntroManager : MonoBehaviour
{
    protected PlayableDirector _director;
    
    private void Start()
    {
        _director = GetComponent<PlayableDirector>();
    }

    public void PlayIntro()
    {
        _director.Play();
    }
}
