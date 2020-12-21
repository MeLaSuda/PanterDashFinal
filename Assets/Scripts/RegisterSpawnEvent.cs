using UnityEngine;
using System.Collections;
using MoreMountains.Tools;

public class RegisterSpawnEvent : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// The object has spawned
    /// </summary>
    protected virtual void OnSpawnComplete()
    {
        
    }		

    /// <summary>
    /// On enable, we register to the OnObjectSpawned event
    /// </summary>
    void OnEnable()
    {
        GetComponent<MMPoolableObject>().OnSpawnComplete += OnSpawnComplete;
    }
    
    /// <summary>
    /// On disable, we unregister to the OnObjectSpawned event
    /// </summary>
    void OnDisable()
    {
        GetComponent<MMPoolableObject>().OnSpawnComplete -= OnSpawnComplete;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        //__ We have collided with a collectable
        //Debug.Log(col.gameObject.name + " : " + gameObject.name + " : " + Time.time);
        if(col.gameObject.layer == 13)
        {
            Debug.Log(col.gameObject.name + " : " + gameObject.name + " : " + Time.time);
            GetComponent<MMPoolableObject>().Destroy();
        }
    }
}
