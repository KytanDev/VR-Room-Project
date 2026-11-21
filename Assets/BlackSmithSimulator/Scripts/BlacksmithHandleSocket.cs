
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class BlacksmithHandleSocket : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MetalWorkpiece workpiece;
    [SerializeField] private XRSocketInteractor socket;
    [SerializeField] private WeaponScoring scoring;

    private bool completed;

    private void Awake()
    {
        if (socket == null)
            socket = GetComponent<XRSocketInteractor>();

        if (workpiece == null)
            workpiece = GetComponentInParent<MetalWorkpiece>();

        if (scoring == null && workpiece != null)
            scoring = workpiece.GetComponent<WeaponScoring>();
    }

    private void OnEnable()
    {
        if (socket != null)
            socket.selectEntered.AddListener(OnHandleAttached);
    }

    private void OnDisable()
    {
        if (socket != null)
            socket.selectEntered.RemoveListener(OnHandleAttached);
    }

    private void Start()
    {
        if (socket != null)
            socket.socketActive = false;
    }

    private void Update()
    {
        if (socket == null || workpiece == null || completed)
            return;

        socket.socketActive = workpiece.IsFinished;
    }

    private void OnHandleAttached(SelectEnterEventArgs args)
    {
        if (completed || workpiece == null ||
            !workpiece.IsFinished)
            return;

        completed = true;
        socket.socketActive = true;

        Debug.Log("Handle attached! Weapon complete.");

        if (scoring != null)
            scoring.CalculateScore();
    }
}
