using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationHandler : MonoBehaviour
{
    public Animator anim;
    public Player player;
    public CharacterController characterController;
    public float speedModifier = 1f;
    void OnAnimatorMove()
    {
        Vector3 deltaPosition = anim.deltaPosition;
        // 可以在这里调整移动速度
        deltaPosition *= speedModifier;
        // 如果使用 CharacterController，使用 Move 方法
        if (characterController != null)
        {
            characterController.Move(deltaPosition);
        }
        else
        {
            // 如果没有 CharacterController，直接修改 Transform 位置
            transform.position += deltaPosition;
        }
        // 如果需要应用根运动的旋转
        transform.rotation *= anim.deltaRotation;
    }
}
