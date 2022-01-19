using System;
using System.Collections;
using UnityEngine;
using MoreMountains.Tools;
using MoreMountains.InfiniteRunnerEngine;

public class TimeChangeManager : MonoBehaviour
{
    public enum TIME_OF_DAY {DAWN, MORN, MIDDAY, TWILIGHT, EVE};

    TIME_OF_DAY _currentTimeOfDay;
    GameObject textureObject;
    private SpriteRenderer _spriteRenderer;
    
    public Sprite dawnSprite; 
    public Sprite mornSprite;
    public Sprite midSprite;
    public Sprite twilightSprite;
    public Sprite eveSprite;

    public Texture dawnTexture; 
    public Texture mornTexture;
    public Texture midTexture;
    public Texture twilightTexture;
    public Texture eveTexture;

    private int _timeCounter;
    private int _daysPassed;
    private bool gameStarted;
    
    void Start()
    {
        textureObject = this.gameObject;
        _currentTimeOfDay = TIME_OF_DAY.DAWN;
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void StartChangeTime()
    {
        textureObject.GetComponent<SpriteRenderer>().material.SetTexture ("_Texture2", dawnTexture);
        StartCoroutine(Blend(1.0f));
        InvokeRepeating("ChangeTime",15,12);
    }

    public void StopChangeTime()
    {
        CancelInvoke("ChangeTime");
        StopCoroutine("Blend");

    }
    
    void ChangeTime()
    {
            ChangeTexture(_currentTimeOfDay);
            StartCoroutine(Blend(2.0f));
            if (_currentTimeOfDay == TIME_OF_DAY.DAWN)
                _currentTimeOfDay = TIME_OF_DAY.MORN;
            else if (_currentTimeOfDay == TIME_OF_DAY.MORN)
                _currentTimeOfDay = TIME_OF_DAY.MIDDAY;
            else if (_currentTimeOfDay == TIME_OF_DAY.MIDDAY)
                _currentTimeOfDay = TIME_OF_DAY.TWILIGHT;
            else if (_currentTimeOfDay == TIME_OF_DAY.TWILIGHT)
                _currentTimeOfDay = TIME_OF_DAY.EVE;
            else if (_currentTimeOfDay == TIME_OF_DAY.EVE)
                _currentTimeOfDay = TIME_OF_DAY.DAWN;

            //_Pick one object "the sky" and work out if a day has passed. 
            if (textureObject.name == "sky")
            {
                _timeCounter += 1;
                if (_timeCounter % 5 == 0)
                {
                    MMEventManager.TriggerEvent(new MMGameEvent("OnDayCompletedEvent"));
                    _daysPassed += 1;
                    GUIManager.Instance.SetDayCount(_daysPassed);
                }
            }
            
    }
    

    IEnumerator Blend(float duration)
    {
        float time = 0;
        float startValue = Mathf.Round(textureObject.GetComponent<SpriteRenderer>().material.GetFloat( "_Blend"));
        float targetValue ;

        if(startValue == 1.0)
            targetValue = 0.0f;
        else
            targetValue = 1.0f;

        while(time < duration)
        {
            textureObject.GetComponent<SpriteRenderer>().material.SetFloat( "_Blend", Mathf.Lerp(startValue, targetValue, time / duration) );
            time += Time.deltaTime;
            yield return null;
        }
        
    }

    public void ChangeTexture(TIME_OF_DAY tod) 
    {

        if(tod == TIME_OF_DAY.DAWN)
        {
            var newTexture = mornTexture;   
            var newSprite = mornSprite;
            if(textureObject.GetComponent<SpriteRenderer>().sprite  == dawnSprite)
            {
                textureObject.GetComponent<SpriteRenderer>().material.SetTexture ("_Texture2", newTexture);
            }
            else
            {
                textureObject.GetComponent<SpriteRenderer>().sprite =  newSprite;
            }
        }		
        else if(tod == TIME_OF_DAY.MORN)
        {
            var newTexture = midTexture;
            var newSprite = midSprite;
            if(textureObject.GetComponent<SpriteRenderer>().sprite  == mornSprite)
            {	
                textureObject.GetComponent<SpriteRenderer>().material.SetTexture ("_Texture2", newTexture);
            }
            else
            {
                textureObject.GetComponent<SpriteRenderer>().sprite =  newSprite;
            }
        }
        else if (tod == TIME_OF_DAY.MIDDAY)
        {
            var newTexture = twilightTexture;
            var newSprite = twilightSprite;
            if(textureObject.GetComponent<SpriteRenderer>().sprite  == midSprite)	
            {
                textureObject.GetComponent<SpriteRenderer>().material.SetTexture ("_Texture2", newTexture);
            }
            else
            {
                textureObject.GetComponent<SpriteRenderer>().sprite =  newSprite;
            }

        } 
        else if (tod == TIME_OF_DAY.TWILIGHT)
        {
            var newTexture = eveTexture;
            var newSprite = eveSprite;
            if(textureObject.GetComponent<SpriteRenderer>().sprite  == twilightSprite)	
                textureObject.GetComponent<SpriteRenderer>().material.SetTexture ("_Texture2", newTexture);
            else
                textureObject.GetComponent<SpriteRenderer>().sprite =  newSprite;

        }
        else if (tod == TIME_OF_DAY.EVE)
        {
            var newTexture = dawnTexture;
            var newSprite = dawnSprite;
            if(textureObject.GetComponent<SpriteRenderer>().sprite  == eveSprite)	
                textureObject.GetComponent<SpriteRenderer>().material.SetTexture ("_Texture2", newTexture);
            else
                textureObject.GetComponent<SpriteRenderer>().sprite =  newSprite;
            
        }

    }

}
