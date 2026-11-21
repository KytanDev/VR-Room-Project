
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class ForgeHeating : MonoBehaviour
{
    [Header("Forge Settings")]
    public float heatingRate = 180f;

    [Header("Bellows")]
    public float bellowsMultiplier = 3f;
    public bool bellowsActive;

    private readonly HashSet<MetalWorkpiece> workpieces =
        new HashSet<MetalWorkpiece>();

    private void Awake()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        box.isTrigger = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        MetalWorkpiece metal =
            other.GetComponentInParent<MetalWorkpiece>();

        if (metal != null && workpieces.Add(metal))
            metal.BeginHeating();
    }

    private void OnTriggerExit(Collider other)
    {
        MetalWorkpiece metal =
            other.GetComponentInParent<MetalWorkpiece>();

        if (metal != null && workpieces.Remove(metal))
            metal.StopHeating();
    }

    private void Update()
    {
        foreach (MetalWorkpiece metal in workpieces)
        {
            if (metal != null)
            {
                float rate = heatingRate * (bellowsActive ? bellowsMultiplier : 1f);
                metal.ApplyHeat(rate);
            }
        }
    }

    public void SetBellowsActive(bool active)
    {
        bellowsActive = active;
    }

    private void OnDisable()
    {
        foreach (MetalWorkpiece metal in workpieces)
        {
            if (metal != null)
                metal.StopHeating();
        }

        workpieces.Clear();
    }
}
