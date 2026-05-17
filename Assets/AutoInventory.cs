using UnityEngine;
using UnityEngine.UI;

public class AutoInventory : MonoBehaviour
{
    [Header("Настройки")]
    public KeyCode toggleKey = KeyCode.I;     // Клавиша открытия/закрытия
    public Vector2 inventorySize = new Vector2(400, 300);  // Размер окна инвентаря

    [Header("Цвета")]
    public Color backgroundColor = new Color(0.1f, 0.1f, 0.2f, 0.9f);
    public Color slotColor = new Color(0.2f, 0.2f, 0.3f, 1f);

    [Header("Сетка")]
    public int columns = 4;    // Количество колонок
    public int rows = 4;       // Количество рядов
    public float slotSize = 60;
    public float slotSpacing = 10;

    private GameObject inventoryCanvas;
    private bool isOpen = false;
    private static bool inventoryCreated = false;  // Флаг, что инвентарь уже создан

    void Awake()
    {
        // Этот объект не будет уничтожаться при загрузке новых сцен
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // Создаём инвентарь только один раз за всю игру
        if (!inventoryCreated)
        {
            CreateFullInventory();
            inventoryCreated = true;
        }
    }

    void CreateFullInventory()
    {
        // 1. Создаём Canvas
        GameObject canvasGO = new GameObject("InventoryCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        // 2. Создаём саму панель инвентаря
        inventoryCanvas = canvasGO;

        GameObject panelGO = new GameObject("InventoryPanel");
        panelGO.transform.SetParent(canvasGO.transform);

        // Настройка размеров и позиции
        RectTransform panelRect = panelGO.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = inventorySize;
        panelRect.anchoredPosition = Vector2.zero;

        // Фон панели
        Image panelImage = panelGO.AddComponent<Image>();
        panelImage.color = backgroundColor;

        // 3. Добавляем заголовок
        GameObject titleGO = new GameObject("Title");
        titleGO.transform.SetParent(panelGO.transform);
        Text titleText = titleGO.AddComponent<Text>();
        titleText.text = "ИНВЕНТАРЬ";
        titleText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        titleText.fontSize = 24;
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.color = Color.white;

        RectTransform titleRect = titleGO.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0, 1);
        titleRect.anchorMax = new Vector2(1, 1);
        titleRect.sizeDelta = new Vector2(0, 40);
        titleRect.anchoredPosition = new Vector2(0, -20);

        // 4. Создаём контейнер для сетки слотов
        GameObject gridGO = new GameObject("GridSlots");
        gridGO.transform.SetParent(panelGO.transform);
        RectTransform gridRect = gridGO.AddComponent<RectTransform>();
        gridRect.anchorMin = new Vector2(0, 0);
        gridRect.anchorMax = new Vector2(1, 1);
        gridRect.offsetMin = new Vector2(10, 10);
        gridRect.offsetMax = new Vector2(-10, -50);

        // Добавляем Grid Layout Group для автоматического выравнивания
        GridLayoutGroup gridLayout = gridGO.AddComponent<GridLayoutGroup>();
        gridLayout.cellSize = new Vector2(slotSize, slotSize);
        gridLayout.spacing = new Vector2(slotSpacing, slotSpacing);
        gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayout.constraintCount = columns;

        // 5. Создаём пустые слоты
        for (int i = 0; i < columns * rows; i++)
        {
            GameObject slot = new GameObject($"Slot_{i}");
            slot.transform.SetParent(gridGO.transform);

            // Добавляем фон для слота
            Image slotImage = slot.AddComponent<Image>();
            slotImage.color = slotColor;

            // Добавляем рамку
            Outline outline = slot.AddComponent<Outline>();
            outline.effectColor = new Color(0.8f, 0.8f, 0.9f);
            outline.effectDistance = new Vector2(1, -1);
        }

        // 6. Добавляем кнопку закрытия (крестик)
        GameObject closeButtonGO = new GameObject("CloseButton");
        closeButtonGO.transform.SetParent(panelGO.transform);

        RectTransform closeRect = closeButtonGO.AddComponent<RectTransform>();
        closeRect.anchorMin = new Vector2(1, 1);
        closeRect.anchorMax = new Vector2(1, 1);
        closeRect.sizeDelta = new Vector2(30, 30);
        closeRect.anchoredPosition = new Vector2(-10, -10);

        Image closeImage = closeButtonGO.AddComponent<Image>();
        closeImage.color = Color.red;

        Button closeButton = closeButtonGO.AddComponent<Button>();
        closeButton.targetGraphic = closeImage;
        closeButton.onClick.AddListener(() => ToggleInventory());

        GameObject closeTextGO = new GameObject("X");
        closeTextGO.transform.SetParent(closeButtonGO.transform);
        Text closeText = closeTextGO.AddComponent<Text>();
        closeText.text = "X";
        closeText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        closeText.fontSize = 20;
        closeText.alignment = TextAnchor.MiddleCenter;
        closeText.color = Color.white;

        RectTransform closeTextRect = closeTextGO.GetComponent<RectTransform>();
        closeTextRect.anchorMin = Vector2.zero;
        closeTextRect.anchorMax = Vector2.one;
        closeTextRect.offsetMin = Vector2.zero;
        closeTextRect.offsetMax = Vector2.zero;

        // 7. Скрываем инвентарь по умолчанию
        canvasGO.SetActive(false);

        // 8. ВАЖНО! Чтобы Canvas не уничтожался при загрузке новых уровней
        DontDestroyOnLoad(canvasGO);

        Debug.Log("✅ Инвентарь автоматически создан! Нажмите 'I' для открытия.");
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleInventory();
        }
    }

    public void ToggleInventory()
    {
        if (inventoryCanvas == null) return;

        isOpen = !isOpen;
        inventoryCanvas.SetActive(isOpen);

        // Опционально: пауза при открытии инвентаря
        if (isOpen)
        {
            // Time.timeScale = 0f;  // Раскомментируйте, если нужна пауза
        }
        else
        {
            // Time.timeScale = 1f;
        }
    }
}