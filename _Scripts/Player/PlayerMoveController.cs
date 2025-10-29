using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveController : MonoBehaviour
{
    public CharacterController characterController;
    private Vector3 frameTranslation = Vector3.zero;
    private float thresholdSpeed;
    private bool hasThreshold;
    public void ResetFrameTranslation()
    {
        frameTranslation = Vector2.zero;
    }
    public void AddTranslation(Vector3 ammount)
    {
        frameTranslation += ammount;
    }
    public void DoTranslation()
    {
        if (hasThreshold)
        {
            float limitSpeedMagnitude = thresholdSpeed * Time.deltaTime;
            if (frameTranslation.magnitude > limitSpeedMagnitude)
            {
                frameTranslation = frameTranslation.normalized * limitSpeedMagnitude;
            }
        }
        Debug.Log("frame " + frameTranslation);
        characterController.Move(frameTranslation);
    }
    public void SetVelocityThreshold(float speed)
    {
        hasThreshold = true;
        thresholdSpeed = speed;
    }
}
