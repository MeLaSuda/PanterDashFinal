using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class LimitCameraMovement : MonoBehaviour
{
    protected CinemachineVirtualCamera _camera;
    protected CinemachineCameraOffset _offset;
    protected float _clampPos;
    void Start()
    {
        _camera = GetComponent<CinemachineVirtualCamera>();
        _offset = GetComponent<CinemachineCameraOffset>();
        _clampPos = _offset.m_Offset.y;
    }

    // Update is called once per frame
    void Update()
    {
        if(_camera.Follow==null)
            return;
        
        var playerPos = _camera.Follow.position;
        var _offsetChange = (_clampPos - playerPos.y) ;
        _offset.m_Offset.y = _offsetChange;
        var Ypos = Mathf.Clamp(_offset.m_Offset.y, 0.0f, 4.5f);
        _offset.m_Offset.y = Ypos;
    }
    


}
