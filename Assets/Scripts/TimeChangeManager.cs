using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class TimeChangeManager : MonoBehaviour
{
    enum TIME_OF_DAY {DAWN, MORN, MIDDAY, TWILIGHT, EVE};

    TIME_OF_DAY _currentTimeOfDay;
    GameObject textureObject;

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

    void Start()
    {
        textureObject = this.gameObject;
        _currentTimeOfDay = TIME_OF_DAY.DAWN;
	    InvokeRepeating("ChangeTime",30,30);

    }

    void ChangeTime()
    {
        ChangeTexture(_currentTimeOfDay);
	    StartCoroutine(Blend(8.0f));
        if(_currentTimeOfDay == TIME_OF_DAY.DAWN)
            _currentTimeOfDay = TIME_OF_DAY.MORN;
        else if(_currentTimeOfDay == TIME_OF_DAY.MORN)
            _currentTimeOfDay = TIME_OF_DAY.MIDDAY;
        else if(_currentTimeOfDay == TIME_OF_DAY.MIDDAY)
            _currentTimeOfDay = TIME_OF_DAY.TWILIGHT;
        else if(_currentTimeOfDay == TIME_OF_DAY.TWILIGHT)
            _currentTimeOfDay = TIME_OF_DAY.EVE;
        else if(_currentTimeOfDay == TIME_OF_DAY.EVE)
            _currentTimeOfDay = TIME_OF_DAY.DAWN;
        else{}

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

    void ChangeTexture(TIME_OF_DAY tod) 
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
