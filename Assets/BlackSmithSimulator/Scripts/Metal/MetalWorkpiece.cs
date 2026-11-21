
using UnityEngine;

public class MetalWorkpiece : MonoBehaviour
{
    [Header("Forging Stages")]
    public GameObject[] stages;
    public int hitsPerStage = 5;
    public int currentStage = 0;
    public int currentHits = 0;

    [Header("Temperature")]
    public float temperature = 20f;
    public float ambientTemperature = 20f;
    public float maxTemperature = 1200f;
    public float coolingRate = 25f;
    public float minimumForgingTemperature = 650f;

    [Header("Quality")]
    [Range(0, 100)] public float quality = 100f;
    public float coldHitPenalty = 5f;

    [Header("Colours")]
    public Color coldColor = Color.gray;
    public Color hotColor = new Color(1f, 0.35f, 0f);

    private int heatSources;
    private Renderer[][] stageRenderers;
    private MaterialPropertyBlock propertyBlock;

    public bool IsHot => temperature >= minimumForgingTemperature;
    public bool IsFinished => stages != null &&
                              stages.Length > 0 &&
                              currentStage == stages.Length - 1 &&
                              currentHits >= hitsPerStage;

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();
        stageRenderers = new Renderer[stages.Length][];

        for (int i = 0; i < stages.Length; i++)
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
                temperature,
                ambientTemperature,
                coolingRate * Time.deltaTime);
        }

        UpdateAppearance();
    }

    public void RegisterHit()
    {
        if (IsFinished) return;

        if (!IsHot)
        {
            quality = Mathf.Max(0f, quality - coldHitPenalty);
            Debug.Log("Metal too cold! Reheat it.");
            return;
        }

        currentHits++;

        Debug.Log("Forging: " + currentHits + "/" + hitsPerStage);

        if (currentHits >= hitsPerStage)
        {
            if (currentStage < stages.Length - 1)
            {
                currentStage++;
                currentHits = 0;
                UpdateStage();
            }
            else
            {
                Debug.Log("Forging complete! Quality: " + quality);
            }
        }
    }

    private void UpdateStage()
    {
        for (int i = 0; i < stages.Length; i++)
        {
            if (stages[i] != null)
                stages[i].SetActive(i == currentStage);
        }

        UpdateAppearance();
    }

    private void UpdateAppearance()
    {
        float heat = Mathf.InverseLerp(
            400f, maxTemperature, temperature);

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

    public void BeginHeating()
    {
        heatSources++;
    }

    public void StopHeating()
    {
        heatSources = Mathf.Max(0, heatSources - 1);
    }

    public void ApplyHeat(float degreesPerSecond)
    {
        temperature = Mathf.MoveTowards(
            temperature,
            maxTemperature,
            degreesPerSecond * Time.deltaTime);
    }

    public void CoolRapidly(float degreesPerSecond)
    {
        temperature = Mathf.MoveTowards(
            temperature,
            ambientTemperature,
            degreesPerSecond * Time.deltaTime);
    }
}
