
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

    private void Start()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartCommission);

        RefreshBoard();
    }

    private void Update()
    {
        RefreshBoard();
    }

    private void RefreshBoard()
    {
        if (stateMachine == null)
            return;

        float progress = stateMachine.Progress;

        if (progressFill != null)
            progressFill.fillAmount = progress;

        if (progressText != null)
            progressText.text =
                Mathf.RoundToInt(progress * 100f) + "%";

        if (objectiveText != null)
            objectiveText.text = GetObjective();
    }

    private string GetObjective()
    {
        switch (stateMachine.currentState)
        {
            case ForgingState.Unheated:
                return "Heat the metal in the forge";

            case ForgingState.Heating:
                return "Use the bellows to heat the metal";

            case ForgingState.Forgeable:
                return "Place the metal on the anvil";

            case ForgingState.Forging:
                return "Hammer the blade into shape";

            case ForgingState.BladeFinished:
                return "Attach the sword handle";

            case ForgingState.Assembled:
                return "Commission complete!";

            default:
                return "Forge an iron sword";
        }
    }

    public void RestartCommission()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex);
    }
}
