using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class MainmapStoryUI : MonoBehaviour
{
    private const string MainmapSceneName = "Mainmap";
    private const float FloatHeight = 9f;
    private const float FloatSpeed = 1.6f;

    private static readonly string[] Titles =
    {
        "잿더미에서 시작된 길",
        "숲을 지나 불길을 향해",
        "불길 뒤에 남은 진실",
        "폭풍이 걷힌 자리"
    };

    private static readonly string[] Stories =
    {
        "마을에 돌아왔을 때, 익숙한 저녁 냄새 대신 젖은 재와 타는 나무 냄새가 골목을 채우고 있었다. 집은 무너져 있었고, 가족을 부르는 내 목소리에 대답하는 사람은 없었다. 나는 그날 드래곤이 마을을 습격했다는 것, 그리고 모든 것이 불탔다는 것밖에 알지 못했다.\n\n불을 뿜는 드래곤의 짓이라고 믿었다. 믿지 않으면 어디로 가야 할지도 알 수 없었으니까. 떠날 채비도, 제대로 된 계획도 없었다. 가족의 이름을 마음속으로 되뇌며 마을을 뒤로했다. 드래곤이 있다는 소문이 들리는 곳부터 찾아갈 생각이었다.",

        "숲의 흰 드래곤을 쓰러뜨린 뒤에도 손끝의 떨림은 쉽게 가라앉지 않았다. 전투가 끝나자 나뭇잎 사이로 바람 부는 소리와 내 거친 숨소리가 다시 들렸다. 처음 마주한 드래곤은 내가 찾던 상대가 아니었다. 그래도 길을 돌릴 수는 없었다.\n\n숲에 숨어 있던 나무꾼들은 산맥 쪽에서 붉은 드래곤을 보았다고 했다. 그 말을 듣는 순간, 잿더미가 된 집이 다시 눈앞에 떠올랐다. 나는 상처를 대충 감싸고 산으로 향했다. 이번에는 정말 그날의 드래곤을 만날 수 있으리라 생각했다.",

        "붉은 드래곤이 쓰러졌을 때, 오래 붙잡고 있던 분노도 끝날 줄 알았다. 하지만 산에는 식어 가는 사체와 바람 소리만 남았다. 나는 가까운 큰 마을로 내려가 상인들에게 드래곤 사체의 처리를 맡겼다. 거래 도중 고향 마을의 이름을 꺼내자, 그날 그곳을 지나던 상단의 생존자가 내 말을 가로막았다.\n\n그는 불이 번지기 전에 푸른 드래곤이 마을 위를 날았고, 번개가 지붕을 내리치는 광경을 보았다고 했다. 나는 타 버린 마을만 보고 불의 드래곤을 범인이라 단정했다. 이제 찾아야 할 상대가 누구인지 안다. 상인이 가리킨 폭풍의 산으로 발길을 돌렸다.",

        "번개 드래곤이 쓰러지자 먹구름 사이로 처음 보는 맑은 하늘이 드러났다. 나는 한동안 그 자리에 서 있었다. 가족을 죽인 드래곤을 찾아냈지만, 돌아갈 집도 기다리는 사람도 다시 생기지는 않았다. 싸움이 끝났다는 사실보다 그 빈자리가 더 크게 느껴졌다.\n\n마을로 돌아가는 길, 나는 길가의 작은 불빛들을 오래 바라보았다. 누군가의 저녁이 이어지고, 누군가는 가족에게 돌아가고 있을 것이다. 내가 잃은 것을 되찾을 수는 없다. 그래도 다른 이들이 같은 밤을 맞지 않도록 싸울 수는 있다. 그 마음을 안고 다시 걸음을 옮겼다."
    };

    private UnityEngine.UI.Button storyButton;
    private RectTransform buttonRect;
    private RectTransform storyPanel;
    private GameObject backdrop;
    private UnityEngine.UI.Text titleText;
    private UnityEngine.UI.Text bodyText;
    private Vector2 restingPosition;
    private Quaternion restingRotation;
    private Vector3 authoredPanelScale;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSceneBinding()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void RegisterSceneBinding()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
        HandleSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != MainmapSceneName)
            return;

        UnityEngine.UI.Button button = null;
        RectTransform panel = null;
        RectTransform[] rects = Object.FindObjectsByType<RectTransform>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (RectTransform rect in rects)
        {
            if (rect.gameObject.scene != scene)
                continue;

            if (rect.name == "Story")
                button = rect.GetComponent<UnityEngine.UI.Button>();
            else if (rect.name == "StoryUI")
                panel = rect;
        }

        if (button == null || panel == null ||
            button.GetComponent<MainmapStoryUI>() != null)
            return;

        button.gameObject.AddComponent<MainmapStoryUI>().Initialize(button, panel);
    }

    private void Initialize(UnityEngine.UI.Button button, RectTransform panel)
    {
        storyButton = button;
        buttonRect = button.GetComponent<RectTransform>();
        storyPanel = panel;
        restingPosition = buttonRect.anchoredPosition;
        restingRotation = buttonRect.localRotation;
        authoredPanelScale = storyPanel.localScale;

        Font koreanFont = Font.CreateDynamicFontFromOSFont(
            new[] { "Noto Sans KR", "Malgun Gothic", "Apple SD Gothic Neo" }, 30);

        BuildBackdrop();
        titleText = CreateText("StoryTitle", koreanFont, 50,
            new Vector2(0f, 285f), new Vector2(950f, 90f),
            TextAnchor.MiddleCenter);
        bodyText = CreateText("StoryBody", koreanFont, 35,
            new Vector2(0f, -80f), new Vector2(960f, 620f),
            TextAnchor.UpperLeft);
        bodyText.lineSpacing = 1.1f;

        storyButton.onClick.AddListener(Open);
        storyPanel.gameObject.SetActive(false);
        backdrop.SetActive(false);
    }

    private void BuildBackdrop()
    {
        GameObject backdropObject = new GameObject(
            "StoryBackdrop", typeof(RectTransform),
            typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
        backdropObject.transform.SetParent(storyPanel.parent, false);
        RectTransform rect = backdropObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        UnityEngine.UI.Image backdropImage =
            backdropObject.GetComponent<UnityEngine.UI.Image>();
        backdropImage.color = new Color(0f, 0f, 0f, 0.55f);
        backdropImage.raycastTarget = true;
        backdropObject.GetComponent<UnityEngine.UI.Button>()
            .onClick.AddListener(Close);

        backdropObject.transform.SetSiblingIndex(storyPanel.GetSiblingIndex());
        storyPanel.SetAsLastSibling();
        backdrop = backdropObject;
    }

    private UnityEngine.UI.Text CreateText(string objectName, Font font,
        int fontSize, Vector2 position, Vector2 size, TextAnchor alignment)
    {
        GameObject textObject = new GameObject(
            objectName, typeof(RectTransform), typeof(UnityEngine.UI.Text));
        textObject.transform.SetParent(storyPanel, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        UnityEngine.UI.Text text = textObject.GetComponent<UnityEngine.UI.Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.alignment = alignment;
        text.color = new Color(0.2f, 0.11f, 0.055f);
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        text.raycastTarget = false;
        return text;
    }

    private void Update()
    {
        if (buttonRect == null)
            return;

        float wave = Mathf.Sin(Time.unscaledTime * FloatSpeed);
        buttonRect.anchoredPosition = restingPosition + Vector2.up * (wave * FloatHeight);
        buttonRect.localRotation = restingRotation *
            Quaternion.Euler(0f, 0f, Mathf.Sin(Time.unscaledTime * 1.2f) * 2f);
    }

    private void Open()
    {
        int page = PlayerPrefs.GetInt("Stage3Cleared", 0) == 1 ? 3 :
            PlayerPrefs.GetInt("Stage2Cleared", 0) == 1 ? 2 :
            PlayerPrefs.GetInt("Stage1Cleared", 0) == 1 ? 1 : 0;

        titleText.text = Titles[page];
        bodyText.text = Stories[page];
        FitPanelToScreen();
        backdrop.SetActive(true);
        storyPanel.gameObject.SetActive(true);
    }

    private void FitPanelToScreen()
    {
        RectTransform canvasRect = storyPanel.parent as RectTransform;
        if (canvasRect == null || storyPanel.rect.width <= 0f ||
            storyPanel.rect.height <= 0f)
            return;

        float scale = Mathf.Min(1f,
            (canvasRect.rect.width - 40f) / storyPanel.rect.width,
            (canvasRect.rect.height - 40f) / storyPanel.rect.height);
        storyPanel.localScale = authoredPanelScale * Mathf.Max(0.1f, scale);
    }

    private void Close()
    {
        storyPanel.gameObject.SetActive(false);
        backdrop.SetActive(false);
    }

    private void OnDestroy()
    {
        if (storyButton != null)
            storyButton.onClick.RemoveListener(Open);
    }
}
