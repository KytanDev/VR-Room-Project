using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CommissionBoardUI : MonoBehaviour
{
    [Header("References")]
    public BlacksmithStateMachine stateMachine;

    [Header("UI")]
    public TMP_Text objectiveText;
    public TMP_Text progressText;
    public Image progressFill;
    public Button restartButton;
    public TMP_Text temperatureText; // Optional. Leave empty if not using it.

    private MetalWorkpiece metal;

    private void Awake()
    {
        if (stateMachine != null)
            metal = stateMachine.GetComponent<MetalWorkpiece>();
    }

    private void OnEnable()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartCommission);
    }

    private void OnDisable()
    {
        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartCommission);
    }

    private void Update()
    {
        if (stateMachine == null) return;

        float progress = stateMachine.Progress;
        if (progressFill != null)
            progressFill.fillAmount = progress;
        if (progressText != null)
            progressText.text = Mathf.RoundToInt(progress * 100f) + "% FORGED";
        if (objectiveText != null)
            objectiveText.text = GetObjective();

        if (temperatureText != null && metal != null)
        {
            string rating = metal.temperature < metal.minimumForgingTemperature
                ? "TOO COLD" :
                metal.temperature < 800f ? "WARM" :
                metal.temperature <= 1050f ? "IDEAL" : "TOO HOT";
            temperatureText.text = $"METAL: {metal.temperature:F0} C  |  {rating}";
        }
    }

    private string GetObjective()
    {
        switch (stateMachine.currentState)
        {
            case ForgingState.Unheated:
                return "HEAT THE BILLET";
            case ForgingState.Heating:
                return "WORK THE BELLOWS / REHEAT";
            case ForgingState.Forgeable:
                return "PUT IT ON THE ANVIL";
            case ForgingState.Forging:
                return "KEEP HAMMERING, YOU DONKEY";
            case ForgingState.BladeFinished:
                return "ATTACH THE SWORD HANDLE";
            case ForgingState.Assembled:
                return "COMMISSION COMPLETE!";
            default:
                return "FORGE AN IRON SWORD";
        }
    }

    public void RestartCommission()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        Debug.Log("Restart button clicked - reloading " + sceneName);

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("Cannot reload '" + sceneName +
                "'. Add this scene to File > Build Profiles > Scene List " +
                "(or File > Build Settings > Scenes In Build).");
            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}
