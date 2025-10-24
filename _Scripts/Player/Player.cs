using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Animator anim;
    public Vector3 moveDir;
    private float moveSpeed = 2f;
    private CharacterController characterController;
    [SerializeField]
    private PlayerMoveStateMachine playerMoveStateMachine;
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        anim = GetComponentInChildren<Animator>();
        playerMoveStateMachine.InitPlayer(this);
    }
    void Update()
    {
        playerMoveStateMachine.Update();
    }
    public void DoMove()
    {
        characterController.Move(moveDir * Time.deltaTime * moveSpeed);
    }
}
