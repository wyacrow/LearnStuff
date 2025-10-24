using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : Singleton<CameraManager>
{
    public Camera mainCamera;
    protected override void Awake()
    {
        base.Awake();
        mainCamera = Camera.main;
    }

}
