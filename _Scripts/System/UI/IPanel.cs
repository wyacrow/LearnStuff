using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPanel
{
    void OnShow();
    void Init();
    void OnHide();
    void Close();
}