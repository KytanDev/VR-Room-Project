using TMPro;
using UnityEngine;

// Creates a world-space TextMeshPro popup without requiring a Canvas or prefab.
public class HammerImpactPopup : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private float lifetime = 3.5f;
    [SerializeField] private float riseSpeed = 0.22f;

    private TextMeshPro label;
    private Color originalColor;
    private float elapsed;
    private Camera viewer;

    private static readonly string[] WeakLines =
    {
        "WHAT WAS THAT? DID YOU NOT EAT YOUR DINNER?",
        "HIT THE FUCKER HARDER!",
        "ARE YOU FORGING A SWORD OR PETTING IT?",
        "MY NAN HITS HARDER THAN THAT!"
    };

    private static readonly string[] MediumLines =
    {
        "PUT YOUR BACK INTO IT!",
        "I'VE SEEN STRONGER HANDSHAKES!",
        "THAT'S A START, I SUPPOSE.",
        "IT'S AN ANVIL, NOT A FUCKING PIANO!"
    };

    private static readonly string[] GoodLines =
    {
        "THERE WE FUCKING GO!",
        "NOW YOU'RE GETTING SOMEWHERE!",
        "NOT BAD FOR AN APPRENTICE!",
        "ALRIGHT, CALM DOWN THOR!"
    };

    private static readonly string[] GreatLines =
    {
        "OH SO YOU THINK YOU'RE A BIG MAN?",
        "JESUS CHRIST, WHO HURT YOU?",
        "THE ANVIL HAS A FUCKING FAMILY!",
        "THAT'S IT, SHOW THE METAL WHO'S BOSS!"
    };

    public static void Spawn(Vector3 contactPosition, int points, bool tooCold)
    {
        string message;
        Color colour;

        if (tooCold)
        {
            message = "IT'S COLD, YOU DONKEY! HEAT IT FIRST!";
            colour = new Color(1f, 0.45f, 0.35f);
        }
        else
        {
            string[] lines = points <= 2 ? WeakLines :
                             points <= 4 ? MediumLines :
                             points <= 7 ? GoodLines : GreatLines;

            message = lines[Random.Range(0, lines.Length)];
            colour = points <= 2 ? new Color(1f, 0.43f, 0.36f) :
                     points <= 4 ? new Color(1f, 0.68f, 0.36f) :
                     points <= 7 ? new Color(1f, 0.87f, 0.52f) :
                                   new Color(0.55f, 1f, 0.7f);
        }

        GameObject popup = new GameObject("Hammer Impact Feedback", typeof(RectTransform));
        popup.transform.position = contactPosition + Vector3.up * 0.32f +
                                  Vector3.right * Random.Range(-0.08f, 0.08f);
        popup.transform.localScale = Vector3.one * 0.055f;
        popup.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        TextMeshPro text = popup.AddComponent<TextMeshPro>();
        text.text = message + (tooCold ? "" : $"\n+{points} FORGING POINTS");
        text.fontSize = 10.5f;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = true;
        text.overflowMode = TextOverflowModes.Overflow;
        text.rectTransform.sizeDelta = new Vector2(16f, 3.5f);
        text.color = colour;
        text.outlineWidth = 0.2f;
        text.outlineColor = Color.black;

        HammerImpactPopup movement = popup.AddComponent<HammerImpactPopup>();
        movement.label = text;
        movement.originalColor = colour;
        movement.viewer = Camera.main;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        transform.position += Vector3.up * (riseSpeed * Time.deltaTime);

        if (viewer == null) viewer = Camera.main;
        if (viewer != null)
        {
            Vector3 direction = transform.position - viewer.transform.position;

            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }

        if (label != null)
        {
            Color faded = originalColor;
            faded.a = Mathf.Clamp01(1f - elapsed / lifetime);
            label.color = faded;
        }

        if (elapsed >= lifetime)
            Destroy(gameObject);
    }
}
