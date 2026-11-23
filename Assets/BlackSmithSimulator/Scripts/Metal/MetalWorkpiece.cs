using UnityEngine;

public class MetalWorkpiece : MonoBehaviour
{
    [Header("Forging Stages")]
    public GameObject[] stages;
    [Min(1)] public int pointsPerStage = 100;
    [Min(0)] public int forgingPoints = 0;
    public int currentStage = 0;

    [Header("Temperature")]
    public float temperature = 20f;
    public float ambientTemperature = 20f;
    public float maxTemperature = 1200f;
    public float coolingRate = 25f;
    public float minimumForgingTemperature = 650f;

    [Header("Quality")]
    [Range(0, 100)] public float quality = 100f;
    public float coldHitPenalty = 5f;
    [Header("Craftsmanship penalties")]
    [Min(0f)] public float weakStrikePenalty = 0.6f;
    [Min(0f)] public float poorTemperaturePenalty = 0.35f;

    [Header("Colours")]
    public Color coldColor = Color.gray;
    public Color hotColor = new Color(1f, 0.35f, 0f);

    private int heatSources;
    private Renderer[][] stageRenderers;
    private MaterialPropertyBlock propertyBlock;

    public int TotalRequiredPoints =>
        Mathf.Max(1, pointsPerStage) * Mathf.Max(0, stages == null ? 0 : stages.Length - 1);

    public float ForgingProgress => TotalRequiredPoints > 0
        ? Mathf.Clamp01((float)forgingPoints / TotalRequiredPoints)
        : 0f;

    public bool IsHot => temperature >= minimumForgingTemperature;
    public bool IsFinished => stages != null && stages.Length > 1 &&
                              currentStage >= stages.Length - 1;

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();
        int stageCount = stages == null ? 0 : stages.Length;
        stageRenderers = new Renderer[stageCount][];

        for (int i = 0; i < stageCount; i++)
        {
            stageRenderers[i] = stages[i] != null
                ? stages[i].GetComponentsInChildren<Renderer>(true)
                : new Renderer[0];
        }

        UpdateStage();
    }

    private void Update()
    {
        if (heatSources == 0)
        {
            temperature = Mathf.MoveTowards(
                temperature, ambientTemperature, coolingRate * Time.deltaTime);
        }

        UpdateAppearance();
    }

    // Returns true when the strike actually contributed forging points.
    public bool RegisterImpact(int points)
    {
        if (IsFinished || TotalRequiredPoints == 0)
            return false;

        if (!IsHot)
        {
            quality = Mathf.Max(0f, quality - coldHitPenalty);
            Debug.Log("Metal too cold! Reheat before forging.");
            return false;
        }

        // Good strikes at sensible temperatures preserve quality.
        // Weak strikes and overheating/underheating lower the final grade.
        if (points < 4)
            quality = Mathf.Max(0f, quality - (4 - points) * weakStrikePenalty);
        if (temperature < 800f || temperature > 1050f)
            quality = Mathf.Max(0f, quality - poorTemperaturePenalty);

        forgingPoints = Mathf.Min(TotalRequiredPoints,
                                 forgingPoints + Mathf.Max(1, points));

        int newStage = Mathf.Clamp(
            forgingPoints / Mathf.Max(1, pointsPerStage), 0, stages.Length - 1);

        if (newStage != currentStage)
        {
            currentStage = newStage;
            UpdateStage();
        }

        Debug.Log($"Impact progress: {forgingPoints}/{TotalRequiredPoints} points");
        if (IsFinished)
            Debug.Log($"Blade finished! Forging quality: {quality:F0}/100");

        return true;
    }

    private void UpdateStage()
    {
        if (stages == null) return;

        for (int i = 0; i < stages.Length; i++)
        {
            if (stages[i] != null)
                stages[i].SetActive(i == currentStage);
        }

        UpdateAppearance();
    }

    private void UpdateAppearance()
    {
        if (stageRenderers == null || propertyBlock == null) return;

        float heat = Mathf.InverseLerp(400f, maxTemperature, temperature);
        Color colour = Color.Lerp(coldColor, hotColor, heat);

        foreach (Renderer[] renderers in stageRenderers)
        {
            foreach (Renderer rend in renderers)
            {
                if (rend == null) continue;

                rend.GetPropertyBlock(propertyBlock);
                propertyBlock.SetColor("_BaseColor", colour);
                propertyBlock.SetColor("_Color", colour);
                rend.SetPropertyBlock(propertyBlock);
            }
        }
    }

    public void BeginHeating() => heatSources++;
    public void StopHeating() => heatSources = Mathf.Max(0, heatSources - 1);

    public void ApplyHeat(float degreesPerSecond)
    {
        temperature = Mathf.MoveTowards(temperature, maxTemperature,
                                        degreesPerSecond * Time.deltaTime);
    }

    public void CoolRapidly(float degreesPerSecond)
    {
        temperature = Mathf.MoveTowards(temperature, ambientTemperature,
                                        degreesPerSecond * Time.deltaTime);
    }
}
