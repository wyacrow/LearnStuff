using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridIndicator : MonoBehaviour
{
    public GameObject gridIndicator;
    public GameObject mapGridIndicator;
    [SerializeField]
    private Grid grid;
    [SerializeField]
    private bool DoShow = false;
    private float heightOffset = 0.1f;
    void Update()
    {
        if (!DoShow)
            return;
        Vector3Int gridPos = grid.WorldToCell(InputHandler.Instance.GetSelectGridPos());
        gridIndicator.transform.position = gridPos + Vector3.up * heightOffset;
    }
    public void ShowIndicator()
    {
        DoShow = true;
        mapGridIndicator.SetActive(true);
    }
    public void HideIndicator()
    {
        DoShow = false;
        mapGridIndicator.SetActive(false);
    }
}
