
using UnityEngine;

[RequireComponent(typeof(DeformableMetal))]
[RequireComponent(typeof(MeshRenderer))]
public class MetalWorkpiece : MonoBehaviour
{
    [Header("Temperature")]
    public float temperature = 20f;
    public float ambientTemperature = 20f;
    public float maxTemperature = 1200f;
    public float coolingRate = 0.025f;

    [Header("Metal Properties")]
    [Range(0f, 1f)] public float hardness = 0.2f;
    [Range(0f, 1f)] public float sharpness = 0f;
    [Range(0f, 1f)] public float quality = 1f;

    [Header("Visuals")]
    public Color coldColor = new Color(0.35f, 0.35f, 0.38f);
    public Color redColor = new Color(0.8f, 0.08f, 0.02f);
    public Color orangeColor = new Color(1f, 0.35f, 0.02f);
    public Color yellowColor = new Color(1f, 0.85f, 0.3f);

    private Material materialInstance;
    private int heatSources;

    public bool IsHot => temperature >= 650f;

    private void Awake()
    {
        materialInstance = GetComponent<MeshRenderer>().material;
    }

    private void Update()
    {
        // Cool naturally unless inside a heat source.
        if (heatSources == 0)
        {
            temperature = Mathf.Lerp(
                temperature,
                ambientTemperature,
                1f - Mathf.Exp(-coolingRate * Time.deltaTime)
            );
        }

        UpdateAppearance();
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
            degreesPerSecond * Time.deltaTime
        );
    }

    public void CoolRapidly(float degreesPerSecond)
    {
        temperature = Mathf.MoveTowards(
            temperature,
            ambientTemperature,
            degreesPerSecond * Time.deltaTime
        );
    }

    private void UpdateAppearance()
    {
        Color targetColor;

        if (temperature < 500f)
        {
            targetColor = coldColor;
        }
        else if (temperature < 750f)
        {
            targetColor = Color.Lerp(
                coldColor, redColor,
                Mathf.InverseLerp(500f, 750f, temperature));
        }
        else if (temperature < 950f)
        {
            targetColor = Color.Lerp(
                redColor, orangeColor,
                Mathf.InverseLerp(750f, 950f, temperature));
        }
        else
        {
            targetColor = Color.Lerp(
                orangeColor, yellowColor,
                Mathf.InverseLerp(950f, 1200f, temperature));
        }

        if (materialInstance.HasProperty("_BaseColor"))
            materialInstance.SetColor("_BaseColor", targetColor);

        if (materialInstance.HasProperty("_Color"))
            materialInstance.SetColor("_Color", targetColor);

        // URP Lit and many Standard shaders support emission.
        if (materialInstance.HasProperty("_EmissionColor"))
        {
            float glow = Mathf.InverseLerp(500f, 1100f, temperature);
            materialInstance.EnableKeyword("_EMISSION");
            materialInstance.SetColor(
                "_EmissionColor", targetColor * glow * 2f);
        }
    }

    private void OnDestroy()
    {
        if (materialInstance != null)
            Destroy(materialInstance);
    }
}
