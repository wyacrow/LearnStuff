using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalManager : MonoBehaviour
{
    public static GlobalManager instance;
    public float playerMoveSpeed = 2;
    public float shootSpeed = 10f;
    public Launcher[] launchers;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        foreach (var launcher in launchers)
        {
            launcher.GenerateBullet();
        }
    }
    public float ShootGap => 1 / shootSpeed;
}
