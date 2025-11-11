using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class InputHandler : Singleton<InputHandler>
{
    public PlayerInput inputActions;
    public LayerMask gridLayer;
    #region Gets

    public Vector2 mousePosition
    {
        get => inputActions.Mouse.MOVE.ReadValue<Vector2>();
    }

    public Vector2 mouseDelta
    {
        get => inputActions.Mouse.DELTA.ReadValue<Vector2>();
    }

    public Vector2 move
    {
        get => inputActions.Player.MOVE.ReadValue<Vector2>();
    }

    public bool isMoving
    {
        get => move.x != 0 || move.y != 0;
    }

    public bool dashFlag
    {
        get => inputActions.Player.DASH.phase == InputActionPhase.Performed;
    }

    public bool clicked
    { 
        get => inputActions.Mouse.PRESS.triggered;
    }

    public bool pressing
    {
        get => inputActions.Mouse.PRESS.phase == InputActionPhase.Performed;
    }
    #endregion
    public bool isMouseOverUI
    {
        get => EventSystem.current.IsPointerOverGameObject();
    }

    protected override void Awake()
    {
        base.Awake();
        inputActions = new PlayerInput();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnEnable()
    {
        inputActions?.Enable();
        inputActions.Player.MOVE.performed += OnMove;
        inputActions.Player.MOVE.canceled += OnStop;
        inputActions.Player.DASH.performed += OnDash;
        inputActions.Player.DASH.canceled += OnDashEnd;
        inputActions.Mouse.PRESS.started += OnPress;
    }

    void OnDisable()
    {
        inputActions?.Disable();
    }

    public Vector3 GetSelectGridPos()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = CameraManager.Instance.mainCamera.nearClipPlane;
        Ray ray = CameraManager.Instance.mainCamera.ScreenPointToRay(mousePos);
        RaycastHit hit;
        Vector3 lastPos = Vector3.zero;
        if (Physics.Raycast(ray, out hit, 100, gridLayer))
        {
            lastPos = hit.point;
        }
        return lastPos;
    }

    #region Callback
    public Action moveStartCallback;
    public Action moveEndCallback;
    public Action dashStartCallback;
    public Action dahsEndCallback;
    public Action leftMouseDownCallback;
    private void OnMove(InputAction.CallbackContext context) => moveStartCallback?.Invoke();
    private void OnStop(InputAction.CallbackContext context) => moveEndCallback?.Invoke();
    private void OnDash(InputAction.CallbackContext context) => dashStartCallback?.Invoke();
    private void OnDashEnd(InputAction.CallbackContext context) => dahsEndCallback?.Invoke();
    private void OnPress(InputAction.CallbackContext context) => leftMouseDownCallback?.Invoke();
    #endregion
}
