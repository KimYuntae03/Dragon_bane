using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public sealed class MainmapExperienceUI : MonoBehaviour
{
    [SerializeField] private Sprite frameSprite;

    private RectTransform canvasRect;
    private RectTransform barRect;
    private Image experienceFill;
    private Text levelText;
    private int displayedLevel = -1;
    private int displayedExperience = -1;
    private int displayedRequirement = -1;
    private float displayedCanvasWidth = -1f;
    private static Sprite solidSprite;

    private void Awake()
    {
        canvasRect = (RectTransform)transform;
        BuildBar();
        Refresh();
    }

    private void Update()
    {
        if (canvasRect.rect.width != displayedCanvasWidth)
            ResizeBar();

        PlayerInventoryManager inventory = PlayerInventoryManager.Instance;
        if (inventory != null &&
            (inventory.PlayerLevel != displayedLevel ||
             inventory.CurrentExperience != displayedExperience ||
             inventory.ExperienceToNextLevel != displayedRequirement))
        {
            Refresh();
        }
    }

    private void BuildBar()
    {
        barRect = new GameObject("ExperienceBar", typeof(RectTransform))
            .GetComponent<RectTransform>();
        barRect.SetParent(canvasRect, false);
        barRect.anchorMin = new Vector2(0.5f, 1f);
        barRect.anchorMax = new Vector2(0.5f, 1f);
        barRect.pivot = new Vector2(0.5f, 0.5f);
        barRect.anchoredPosition = new Vector2(0f, -60f);
        ResizeBar();

        Image track = CreateImage("ExperienceTrack", barRect);
        SetTrackRect(track.rectTransform);
        track.color = new Color(0.025f, 0.055f, 0.11f, 0.92f);

        experienceFill = CreateImage("ExperienceFill", barRect);
        SetTrackRect(experienceFill.rectTransform);
        if (solidSprite == null)
        {
            Texture2D whiteTexture = Texture2D.whiteTexture;
            solidSprite = Sprite.Create(whiteTexture,
                new Rect(0f, 0f, whiteTexture.width, whiteTexture.height),
                new Vector2(0.5f, 0.5f));
        }
        experienceFill.sprite = solidSprite;
        experienceFill.color = new Color(0.08f, 0.52f, 1f, 1f);
        experienceFill.type = Image.Type.Filled;
        experienceFill.fillMethod = Image.FillMethod.Horizontal;
        experienceFill.fillOrigin = (int)Image.OriginHorizontal.Left;
        experienceFill.fillAmount = 0f;

        Image frame = CreateImage("ExperienceFrame", barRect);
        Stretch(frame.rectTransform);
        frame.sprite = frameSprite;
        frame.preserveAspect = false;

        GameObject label = new GameObject("LevelText", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Text), typeof(Shadow));
        label.transform.SetParent(barRect, false);
        RectTransform labelRect = (RectTransform)label.transform;
        labelRect.anchorMin = new Vector2(0.05f, 0.41f);
        labelRect.anchorMax = new Vector2(0.25f, 0.59f);
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        levelText = label.GetComponent<Text>();
        levelText.font = Font.CreateDynamicFontFromOSFont(
            new[] { "Malgun Gothic", "Arial" }, 28);
        levelText.fontSize = 28;
        levelText.fontStyle = FontStyle.Bold;
        levelText.alignment = TextAnchor.MiddleLeft;
        levelText.color = Color.white;
        levelText.raycastTarget = false;
        label.GetComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.9f);
    }

    private void ResizeBar()
    {
        displayedCanvasWidth = canvasRect.rect.width;
        float width = Mathf.Min(1080f, Mathf.Max(300f, displayedCanvasWidth - 32f));
        barRect.sizeDelta = new Vector2(width, Mathf.Min(300f, width / 3f));
    }

    private void Refresh()
    {
        PlayerInventoryManager inventory = PlayerInventoryManager.Instance;
        if (inventory == null)
            return;

        displayedLevel = inventory.PlayerLevel;
        displayedExperience = inventory.CurrentExperience;
        displayedRequirement = inventory.ExperienceToNextLevel;

        levelText.text = $"Lv. {displayedLevel}";
        experienceFill.fillAmount = displayedRequirement <= 0
            ? 1f
            : Mathf.Clamp01((float)displayedExperience / displayedRequirement);
    }

    private static Image CreateImage(string name, Transform parent)
    {
        GameObject child = new GameObject(name, typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        child.transform.SetParent(parent, false);
        Image image = child.GetComponent<Image>();
        image.raycastTarget = false;
        return image;
    }

    private static void SetTrackRect(RectTransform rect)
    {
        rect.anchorMin = new Vector2(0.025f, 0.395f);
        rect.anchorMax = new Vector2(0.975f, 0.605f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
