using System.Collections.Generic;
using UnityEngine;

// Airflow is earned by completed bellows strokes, not by holding a lever down.
[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public class ForgeHeating : MonoBehaviour
{
    [Header("Heating (only while air is available)")]
    [Min(0f)] public float heatingRate = 180f;
    [Min(0f)] public float bellowsMultiplier = 3f;
    [Range(0.05f, 1f)] public float chargePerPump = 0.7f;
    [Min(0.01f)] public float airflowDecayPerSecond = 0.22f;

    [Header("Runtime - read only")]
    [Range(0f, 1f)] public float airflow01;

    [Header("Optional audio / particles")]
    public AudioSource fireLoopSource; // Assign a looping fire AudioSource and clip.
    public ParticleSystem fireParticles; // Optional looping particle system.
    public float fireIdleVolume = 0.15f;
    public float fireWorkingVolume = 0.8f;

    private readonly HashSet<MetalWorkpiece> workpieces = new HashSet<MetalWorkpiece>();
    private ParticleSystem.EmissionModule fireEmission;
    private float baseEmission;

    public bool HasAirflow => airflow01 > 0.02f;
    public bool Contains(MetalWorkpiece workpiece) => workpiece != null && workpieces.Contains(workpiece);

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        if (fireParticles != null)
        {
            fireEmission = fireParticles.emission;
            baseEmission = fireEmission.rateOverTime.constant;
        }
    }

    private void Start()
    {
        if (fireLoopSource != null && fireLoopSource.clip != null)
        {
            fireLoopSource.loop = true;
            if (!fireLoopSource.isPlaying) fireLoopSource.Play();
        }
    }

    public void PumpBellows(float strength = 1f)
    {
        airflow01 = Mathf.Clamp01(airflow01 + chargePerPump * Mathf.Clamp01(strength));
    }

    // Kept only so the old, unused ForgeBellows.cs still compiles.
    // Holding an object does NOT produce heat: a full stroke calls PumpBellows().
    public void SetBellowsActive(bool active) { }

    private void Update()
    {
        airflow01 = Mathf.MoveTowards(airflow01, 0f, airflowDecayPerSecond * Time.deltaTime);

        if (HasAirflow)
        {
            float rate = heatingRate * bellowsMultiplier * airflow01;
            foreach (MetalWorkpiece metal in workpieces)
                if (metal != null) metal.ApplyHeat(rate);
        }

        if (fireLoopSource != null)
            fireLoopSource.volume = Mathf.Lerp(fireIdleVolume, fireWorkingVolume, airflow01);

        if (fireParticles != null)
            fireEmission.rateOverTime = baseEmission * Mathf.Lerp(0.2f, 1.5f, airflow01);
    }

    private void OnTriggerEnter(Collider other)
    {
        MetalWorkpiece metal = other.GetComponentInParent<MetalWorkpiece>();
        if (metal != null && workpieces.Add(metal)) metal.BeginHeating();
    }

    private void OnTriggerExit(Collider other)
    {
        MetalWorkpiece metal = other.GetComponentInParent<MetalWorkpiece>();
        if (metal != null && workpieces.Remove(metal)) metal.StopHeating();
    }

    private void OnDisable()
    {
        foreach (MetalWorkpiece metal in workpieces)
            if (metal != null) metal.StopHeating();
        workpieces.Clear();
        airflow01 = 0f;
    }
}
