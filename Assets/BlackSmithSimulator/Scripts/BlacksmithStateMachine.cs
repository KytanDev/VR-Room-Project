using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public enum ForgingState
{
    Unheated,
    Heating,
    Forgeable,
    Forging,
    BladeFinished,
    Assembled
}

[RequireComponent(typeof(MetalWorkpiece))]
public class BlacksmithStateMachine : MonoBehaviour
{
    [Header("References")]
    public XRSocketInteractor handleSocket;

    [Header("Current State")]
    public ForgingState currentState = ForgingState.Unheated;

    public event Action<ForgingState> OnStateChanged;

    private MetalWorkpiece metal;
    private bool hasBeenHeated;

    public float Progress => metal == null ? 0f : metal.ForgingProgress;

    private void Awake()
    {
        metal = GetComponent<MetalWorkpiece>();
    }

    private void Update()
    {
        if (currentState == ForgingState.Assembled)
            return;

        if (handleSocket != null && handleSocket.hasSelection && metal.IsFinished)
        {
            ChangeState(ForgingState.Assembled);
            return;
        }

        if (metal.IsFinished)
        {
            ChangeState(ForgingState.BladeFinished);
            return;
        }

        if (metal.IsHot)
        {
            hasBeenHeated = true;
            ChangeState(Progress > 0f ? ForgingState.Forging : ForgingState.Forgeable);
            return;
        }

        if (metal.temperature > metal.ambientTemperature + 50f || hasBeenHeated)
            ChangeState(ForgingState.Heating);
        else
            ChangeState(ForgingState.Unheated);
    }

    private void ChangeState(ForgingState newState)
    {
        if (currentState == newState) return;

        currentState = newState;
        Debug.Log("Forging state: " + newState);
        OnStateChanged?.Invoke(newState);
    }
}
