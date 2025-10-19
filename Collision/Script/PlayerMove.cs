using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        Vector3 translate = new Vector3(x, y, 0) * Time.deltaTime * GlobalManager.instance.playerMoveSpeed;
        transform.Translate(translate);
    }
}
