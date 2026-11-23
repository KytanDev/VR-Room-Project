using UnityEngine;
using TMPro;

// Place on a separate floating world-space text object or beside the billet.
public class WorkpieceTemperatureReadout : MonoBehaviour
{
    [SerializeField] private MetalWorkpiece metal;
    [SerializeField] private TMP_Text temperatureLabel;
    [SerializeField] private Vector3 worldOffset = new Vector3(0f, 0.22f, 0f);
    [SerializeField] private bool followBillet = true;
    [SerializeField] private bool faceViewer = true;

    private Camera viewer;

    private void Awake()
    {
        if (temperatureLabel == null)
            temperatureLabel = GetComponent<TMP_Text>();
        viewer = Camera.main;
    }

    private void LateUpdate()
    {
        if (metal == null || temperatureLabel == null) return;
        if (followBillet)
            transform.position = metal.transform.position + worldOffset;
        if (faceViewer)
        {
            if (viewer == null) viewer = Camera.main;
            if (viewer != null)
                transform.rotation = Quaternion.LookRotation(
                    transform.position - viewer.transform.position, Vector3.up);
        }

        float temp = metal.temperature;
        string status = temp < metal.minimumForgingTemperature
            ? "COLD" : temp < 800f ? "WARM" :
            temp <= 1050f ? "IDEAL" : "VERY HOT";
        temperatureLabel.text = $"{temp:F0} C  |  {status}";
        temperatureLabel.color = temp < metal.minimumForgingTemperature
            ? new Color(0.6f, 0.8f, 1f) :
            temp <= 1050f ? new Color(1f, 0.82f, 0.45f) :
            new Color(1f, 0.38f, 0.3f);
    }
}
