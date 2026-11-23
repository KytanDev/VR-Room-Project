using UnityEngine;
using UnityEngine.SceneManagement;

// The scene reloads for each order: no fragile Rigidbody/socket reset code.
// Only the customer request changes; the sword and crafting requirements stay identical.
public class BlacksmithOrderManager : MonoBehaviour
{
    [TextArea(1, 3)] public string[] customerRequests =
    {
        "I want a sword. Just a sword.",
        "Make me the simplest sword a sword can be.",
        "One sword, please. Preferably sword-shaped.",
        "Can you make a sword that actually swords?",
        "Nothing fancy. A long bit of sharp metal will do.",
        "My last sword broke. Make this one less shit.",
        "A sword for a hero. The hero has no budget.",
        "One standard-issue pointy bastard, please.",
        "I don't care what it looks like. Just make it a sword.",
        "A sword. No questions. Especially about the last one."
    };

    public WeaponScoring scoring;
    public IngotSupplyRack ingotRack;
    public GameObject physicalNextOrderButton;

    private static int orderIndex;

    public int OrderNumber => orderIndex + 1;
    public string CurrentRequest => customerRequests != null && customerRequests.Length > 0
        ? customerRequests[orderIndex % customerRequests.Length]
        : "Make a sword.";
    public bool IsComplete => scoring != null && scoring.HasScored;

    private void Start()
    {
        if (physicalNextOrderButton != null) physicalNextOrderButton.SetActive(false);
    }

    private void Update()
    {
        if (physicalNextOrderButton != null && physicalNextOrderButton.activeSelf != IsComplete)
            physicalNextOrderButton.SetActive(IsComplete);
    }

    public void NextOrder()
    {
        if (!IsComplete)
        {
            Debug.LogWarning("Deliver the finished sword to the DoneBin first.");
            return;
        }

        string sceneName = SceneManager.GetActiveScene().name;
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("Add '" + sceneName + "' to File > Build Profiles > Scene List before playing multiple orders.");
            return;
        }

        orderIndex++;
        SceneManager.LoadScene(sceneName);
    }
}
