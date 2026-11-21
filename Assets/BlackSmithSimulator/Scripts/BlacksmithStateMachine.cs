
using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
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
    public ForgingState currentState =
        ForgingState.Unheated;

    public event Action<ForgingState> OnStateChanged;

    private MetalWorkpiece metal;
    private bool hasBeenHeated;

    public float Progress
    {
        get
        {
            if (metal == null || metal.stages == null ||
                metal.stages.Length < 2)
                return 0f;

            float totalHits =
                (metal.stages.Length - 1) *
                metal.hitsPerStage;

            if (totalHits <= 0f)
                return 0f;

            float completedHits =
                metal.currentStage * metal.hitsPerStage +
                metal.currentHits;

            return Mathf.Clamp01(completedHits / totalHits);
        }
    }

    private void Awake()
    {
        metal = GetComponent<MetalWorkpiece>();
    }

    private void Update()
    {
        if (currentState == ForgingState.Assembled)
            return;

        if (handleSocket != null &&
            handleSocket.hasSelection &&
            metal.IsFinished)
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

            if (Progress > 0f)
                ChangeState(ForgingState.Forging);
            else
                ChangeState(ForgingState.Forgeable);

            return;
        }

        if (metal.temperature >
            metal.ambientTemperature + 50f)
        {
            ChangeState(ForgingState.Heating);
        }
        else if (!hasBeenHeated)
        {
            ChangeState(ForgingState.Unheated);
        }
        else
        {
            ChangeState(ForgingState.Heating);
        }
    }

    private void ChangeState(ForgingState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;

        Debug.Log("Forging state: " + newState);

        OnStateChanged?.Invoke(newState);
    }
}
