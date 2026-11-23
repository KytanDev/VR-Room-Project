using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CommissionBoardUI : MonoBehaviour
{
    [Header("References")]
    public BlacksmithStateMachine stateMachine;
    public BlacksmithOrderManager orders;
    public WeaponScoring scoring;
    public ForgeHeating forge;

    [Header("UI")]
    public TMP_Text objectiveText;
    public TMP_Text progressText;
    public Image progressFill;
    public Button restartButton; // Existing scene field; now NEXT ORDER.
    public TMP_Text temperatureText;
    public TMP_Text orderText; // Optional: if absent, request is shown in objectiveText.

    private MetalWorkpiece metal;
    private TMP_Text buttonLabel;

    private void Awake()
    {
        if (stateMachine != null) metal = stateMachine.GetComponent<MetalWorkpiece>();
        if (restartButton != null)
            buttonLabel = restartButton.GetComponentInChildren<TMP_Text>(true);
    }

    private void OnEnable()
    {
        if (restartButton != null) restartButton.onClick.AddListener(NextOrder);
    }

    private void OnDisable()
    {
        if (restartButton != null) restartButton.onClick.RemoveListener(NextOrder);
    }

    private void Update()
    {
        if (stateMachine == null) return;
        float progress = stateMachine.Progress;
        if (progressFill != null) progressFill.fillAmount = progress;
        if (progressText != null)
            progressText.text = Mathf.RoundToInt(progress * 100f) + "% FORGED";

        string request = orders != null
            ? $"ORDER #{orders.OrderNumber}: {orders.CurrentRequest}"
            : "FORGE AN IRON SWORD";
        if (orderText != null) orderText.text = request;
        if (objectiveText != null)
            objectiveText.text = (orderText == null ? request + "\n\n" : "") + GetObjective();

        if (temperatureText != null && metal != null)
        {
            string rating = metal.temperature < metal.minimumForgingTemperature
                ? "TOO COLD" : metal.temperature < 800f ? "WARM" :
                  metal.temperature <= 1050f ? "IDEAL" : "TOO HOT";
            temperatureText.text = $"METAL: {metal.temperature:F0} C  |  {rating}";
        }

        bool complete = scoring != null && scoring.HasScored;
        if (restartButton != null) restartButton.interactable = complete;
        if (buttonLabel != null && buttonLabel.text != "NEXT ORDER")
            buttonLabel.text = "NEXT ORDER";
    }

    private string GetObjective()
    {
        if (scoring != null && scoring.HasScored) return "ORDER COMPLETE! NEXT ORDER UNLOCKED.";
        if (orders != null && orders.ingotRack != null && !orders.ingotRack.HasChosen)
            return "GRAB AN INGOT FROM THE SUPPLY RACK";
        if (stateMachine.currentState == ForgingState.Assembled)
            return "DROP THE FINISHED SWORD IN THE DONE BIN";
        if (stateMachine.currentState == ForgingState.BladeFinished)
            return "TAKE A HANDLE FROM THE RACK AND ATTACH IT";
        if (metal != null && !metal.IsHot && forge != null && forge.Contains(metal))
            return "PUMP THE BELLOWS TO HEAT THE METAL";
        switch (stateMachine.currentState)
        {
            case ForgingState.Unheated: return "PUT THE INGOT IN THE FORGE";
            case ForgingState.Heating: return "PUMP THE BELLOWS / REHEAT";
            case ForgingState.Forgeable: return "PUT IT ON THE ANVIL";
            case ForgingState.Forging: return "KEEP HAMMERING, YOU DONKEY";
            default: return "FORGE AN IRON SWORD";
        }
    }

    public void NextOrder()
    {
        Debug.Log("Next Order UI button clicked.");
        if (orders != null) orders.NextOrder();
    }

    // Backward compatibility with any existing Inspector OnClick references.
    public void RestartCommission() => NextOrder();
}
