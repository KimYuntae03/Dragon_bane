using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DamagePopupSpawner : MonoBehaviour
{
    private const string CriticalIconResourcePath =
        "UI/거친 치명타 충격 번쩍임";
    private const int MaxPooledPopups = 20;

    private static DamagePopupSpawner instance;

    private RectTransform popupLayer;
    private Canvas rootCanvas;
    private Sprite criticalIcon;
    private readonly Queue<DamagePopupUI> availablePopups = new Queue<DamagePopupUI>();

    public static void ShowDamage(
        int damage,
        Vector3 worldPosition,
        bool showCriticalIcon)
    {
        DamagePopupSpawner spawner = EnsureInstance();

        if (spawner == null)
            return;

        spawner.Spawn(damage, worldPosition, showCriticalIcon);
    }

    public static void ShowHeal(int amount, Vector3 worldPosition)
    {
        if (amount <= 0)
            return;

        DamagePopupSpawner spawner = EnsureInstance();
        if (spawner != null)
            spawner.Spawn(amount, worldPosition, false, true);
    }

    private static DamagePopupSpawner EnsureInstance()
    {
        if (instance != null)
            return instance;

        GameObject layerObject = new GameObject(
            "DamagePopupLayer",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(DamagePopupSpawner)
        );

        Canvas canvas = layerObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue - 1;

        RectTransform layerRect = layerObject.GetComponent<RectTransform>();
        instance = layerObject.GetComponent<DamagePopupSpawner>();
        instance.Initialize(canvas, layerRect);
        return instance;
    }

    private void Initialize(Canvas canvas, RectTransform layerRect)
    {
        rootCanvas = canvas;
        popupLayer = layerRect;
        criticalIcon = Resources.Load<Sprite>(CriticalIconResourcePath);
    }

    private void Spawn(
        int damage,
        Vector3 worldPosition,
        bool showCriticalIcon,
        bool isHeal = false)
    {
        Camera worldCamera = Camera.main;
        if (popupLayer == null || worldCamera == null)
            return;

        DamagePopupUI popupUI = availablePopups.Count > 0
            ? availablePopups.Dequeue()
            : CreatePopup();

        popupUI.Show(damage, worldPosition, showCriticalIcon,
            isHeal, worldCamera);
    }

    private DamagePopupUI CreatePopup()
    {
        GameObject popupObject = new GameObject(
            "DamagePopup",
            typeof(RectTransform),
            typeof(CanvasGroup),
            typeof(DamagePopupUI)
        );

        RectTransform popupRect =
            popupObject.GetComponent<RectTransform>();

        popupRect.SetParent(popupLayer, false);
        popupRect.sizeDelta = new Vector2(220f, 90f);

        CanvasGroup canvasGroup =
            popupObject.GetComponent<CanvasGroup>();

        TMP_Text damageText = CreateDamageText(popupRect);
        Image criticalImage = CreateCriticalIcon(popupRect);
        criticalImage.gameObject.SetActive(false);

        DamagePopupUI popupUI =
            popupObject.GetComponent<DamagePopupUI>();

        popupUI.Initialize(
            popupRect,
            canvasGroup,
            damageText,
            criticalImage,
            popupLayer,
            rootCanvas,
            this
        );

        popupObject.SetActive(false);
        return popupUI;
    }

    public void ReturnToPool(DamagePopupUI popup)
    {
        popup.gameObject.SetActive(false);

        if (availablePopups.Count < MaxPooledPopups)
            availablePopups.Enqueue(popup);
        else
            Destroy(popup.gameObject);
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    private TMP_Text CreateDamageText(RectTransform parent)
    {
        GameObject textObject = new GameObject(
            "DamageText",
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        RectTransform textRect =
            textObject.GetComponent<RectTransform>();

        textRect.SetParent(parent, false);
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.sizeDelta = new Vector2(150f, 80f);
        textRect.anchoredPosition = Vector2.zero;

        TextMeshProUGUI text =
            textObject.GetComponent<TextMeshProUGUI>();

        text.fontSize = 54f;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.NoWrap;

        return text;
    }

    private Image CreateCriticalIcon(RectTransform parent)
    {
        GameObject iconObject = new GameObject(
            "HighDamageIcon",
            typeof(RectTransform),
            typeof(Image)
        );

        RectTransform iconRect =
            iconObject.GetComponent<RectTransform>();

        iconRect.SetParent(parent, false);
        iconRect.anchorMin = new Vector2(0.5f, 0.5f);
        iconRect.anchorMax = new Vector2(0.5f, 0.5f);
        iconRect.sizeDelta = new Vector2(62f, 62f);
        iconRect.anchoredPosition = new Vector2(-68f, 0f);

        Image icon = iconObject.GetComponent<Image>();
        icon.sprite = criticalIcon;
        icon.preserveAspect = true;
        icon.raycastTarget = false;

        return icon;
    }
}
