
using UnityEngine;
using TMPro;

[RequireComponent(typeof(MetalWorkpiece))]
public class WeaponScoring : MonoBehaviour
{
    [Header("Scoring")]
    public float forgingWeight = 85f;
    public float assemblyPoints = 15f;

    [Header("UI")]
    public GameObject resultsPanel;
    public TMP_Text scoreText;
    public TMP_Text gradeText;
    public TMP_Text feedbackText;

    private MetalWorkpiece workpiece;
    private WeaponAssembly assembly;
    private bool hasScored;

    private void Awake()
    {
        workpiece = GetComponent<MetalWorkpiece>();
        assembly = GetComponent<WeaponAssembly>();

        if (resultsPanel != null)
            resultsPanel.SetActive(false);
    }

    public void CalculateScore()
    {
        if (hasScored || !workpiece.IsFinished)
            return;

        hasScored = true;

        float forgingScore =
            Mathf.Clamp01(workpiece.quality / 100f)
            * forgingWeight;

        float assemblyScore =
            assembly != null && assembly.isAssembled
                ? assemblyPoints
                : 0f;

        int finalScore = Mathf.RoundToInt(
            Mathf.Clamp(forgingScore + assemblyScore, 0f, 100f));

        string grade = GetGrade(finalScore);

        if (resultsPanel != null)
            resultsPanel.SetActive(true);

        if (scoreText != null)
            scoreText.text = finalScore + " / 100";

        if (gradeText != null)
            gradeText.text = "Grade: " + grade;

        if (feedbackText != null)
        {
            feedbackText.text =
                "Forging: " + forgingScore.ToString("F1") +
                " / " + forgingWeight + "\n" +
                "Assembly: " + assemblyScore.ToString("F1") +
                " / " + assemblyPoints + "\n\n" +
                GetFeedback(finalScore);
        }

        Debug.Log(
            "Weapon completed! Score: " +
            finalScore + " Grade: " + grade);
    }

    private string GetGrade(int score)
    {
        if (score >= 95) return "S";
        if (score >= 85) return "A";
        if (score >= 70) return "B";
        if (score >= 55) return "C";
        if (score >= 40) return "D";
        return "F";
    }

    private string GetFeedback(int score)
    {
        if (score >= 95)
            return "Masterwork! Exceptional craftsmanship.";

        if (score >= 85)
            return "Excellent weapon. Very well forged.";

        if (score >= 70)
            return "Good work. Minor imperfections.";

        if (score >= 55)
            return "Acceptable, but needs improvement.";

        if (score >= 40)
            return "Poor craftsmanship. Practice your technique.";

        return "Failed forging. Try again!";
    }
}
