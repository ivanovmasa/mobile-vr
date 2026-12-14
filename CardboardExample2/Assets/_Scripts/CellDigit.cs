using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CellDigit : MonoBehaviour
{
    [Tooltip("The digit objects on both sides of this cell (not the lines)")]
    [SerializeField] private MeshFilter[] digitMeshFilters;
    [Tooltip("Meshes for digits 0-9, in order")]
    [SerializeField] private Mesh[] digitMeshes = new Mesh[10];

    public void SetDigit(int digit)
    {
        foreach (var meshFilter in digitMeshFilters)
            meshFilter.sharedMesh = digitMeshes[digit];
    }
}
