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
    float textureFloat = 0.0f;
    float trigger  = 0.0f;
    bool triggerChange;


    void Start()
    {
        textureObject = this.gameObject;
        _currentTimeOfDay = TIME_OF_DAY.DAWN;
	    InvokeRepeating("ChangeTime",5,5);

    }

    void ChangeTime()
    {
        

        ChangeTexture(_currentTimeOfDay);
	    Blend();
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

    void Blend()
    {
        if(triggerChange)
        {

            while(trigger >= 0.0f)
            {
                trigger = trigger - 0.001f;
                textureObject.GetComponent<SpriteRenderer>().material.SetFloat( "_Blend", Mathf.Clamp(trigger, 0.0f, 1.0f) );
            }
            trigger = 0.0f;
            triggerChange = false;
        }
        
        else
        {
            while(trigger <= 1.0f)
            {
                trigger = trigger + 0.001f;
                textureObject.GetComponent<SpriteRenderer>().material.SetFloat( "_Blend", Mathf.Clamp(trigger, 0.0f, 1.0f ) );    
            }
            trigger = 1.0f;
            triggerChange = true;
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
