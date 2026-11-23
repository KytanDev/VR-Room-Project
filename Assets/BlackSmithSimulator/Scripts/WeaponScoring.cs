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
    public bool HasScored { get; private set; }

    private void Awake()
    {
        workpiece = GetComponent<MetalWorkpiece>();
        if (resultsPanel != null) resultsPanel.SetActive(false);
    }

    // Called by DoneBin only. True if the commission was scored now.
    public bool CalculateScore()
    {
        if (HasScored || workpiece == null || !workpiece.IsFinished) return false;
        HasScored = true;

        float forgingScore = Mathf.Clamp01(workpiece.quality / 100f) * forgingWeight;
        int finalScore = Mathf.RoundToInt(Mathf.Clamp(forgingScore + assemblyPoints, 0f, 100f));
        string grade = GetGrade(finalScore);

        if (resultsPanel != null) resultsPanel.SetActive(true);
        if (scoreText != null) scoreText.text = finalScore + " / 100";
        if (gradeText != null) gradeText.text = "Grade: " + grade;
        if (feedbackText != null)
        {
            feedbackText.text =
                "Forging: " + forgingScore.ToString("F1") + " / " + forgingWeight + "\n" +
                "Assembly: " + assemblyPoints.ToString("F1") + " / " + assemblyPoints + "\n\n" +
                GetFeedback(finalScore);
        }
        Debug.Log($"Sword delivered! Score: {finalScore}, Grade: {grade}");
        return true;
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
        if (score >= 95) return "ALRIGHT, FUCK OFF AND START YOUR OWN FORGE!";
        if (score >= 85) return "NOT BAD. I'VE SEEN WORSE FROM PROFESSIONALS!";
        if (score >= 70) return "IT'LL DO. PROBABLY WON'T KILL THE OWNER!";
        if (score >= 55) return "I SUPPOSE THAT'S TECHNICALLY A SWORD.";
        if (score >= 40) return "WHO TAUGHT YOU TO FORGE? A FUCKING GOOSE?";
        return "THROW IT BACK IN THE FIRE AND PRETEND THIS NEVER HAPPENED!";
    }
}
