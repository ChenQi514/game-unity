using UnityEngine;

//================================================================================
// 游戏初始化器 - 创建所有游戏对象
//================================================================================
public class GameInit : MonoBehaviour
{
    [Header("颜色设置")]
    public Color playerColor = Color.cyan;
    public Color chenColor = new Color(0.2f, 0.8f, 0.2f);      // 绿色
    public Color yangColor = new Color(1f, 0.8f, 0f);          // 黄色
    public Color zhenColor = new Color(0.6f, 0.4f, 0.8f);      // 紫色

    void Start()
    {
        CreatePlayer();
        CreateNPCs();
        CreateDialogSystem();
        Debug.Log("游戏初始化完成！按 WASD 移动，E 键对话");
    }

    //================================================================================
    // 创建玩家
    //================================================================================
    void CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = Vector3.zero;

        // 视觉
        SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
        sr.color = playerColor;
        CreateSprite(sr, 1f);

        // 控制
        player.AddComponent<SimplePlayer>();

        // 碰撞体
        CircleCollider2D col = player.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.5f;

        // 刚体
        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;
    }

    //================================================================================
    // 创建NPC
    //================================================================================
    void CreateNPCs()
    {
        // 老陈
        CreateNPC("老陈", chenColor, new Vector3(-3, 0, 0), typeof(SimpleNPC_Chen));

        // 小杨
        CreateNPC("小杨", yangColor, new Vector3(3, 0, 0), typeof(SimpleNPC_Yang));

        // 阿珍
        CreateNPC("阿珍", zhenColor, new Vector3(0, 3, 0), typeof(SimpleNPC_Zhen));
    }

    void CreateNPC(string name, Color color, Vector3 pos, System.Type scriptType)
    {
        GameObject npc = new GameObject(name);
        npc.transform.position = pos;
        npc.tag = "NPC";

        // 视觉
        SpriteRenderer sr = npc.AddComponent<SpriteRenderer>();
        sr.color = color;
        CreateSprite(sr, 0.8f);

        // 碰撞体
        CircleCollider2D col = npc.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 2f;

        // NPC脚本
        npc.AddComponent(scriptType);

        // 交互提示
        npc.AddComponent<InteractionPrompt>();
    }

    //================================================================================
    // 创建对话系统
    //================================================================================
    void CreateDialogSystem()
    {
        // 创建Canvas
        GameObject canvasObj = new GameObject("DialogCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // 创建对话框面板
        GameObject panel = new GameObject("DialogPanel");
        panel.transform.SetParent(canvasObj.transform);

        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0);
        panelRect.anchorMax = new Vector2(0.5f, 0);
        panelRect.pivot = new Vector2(0.5f, 0);
        panelRect.anchoredPosition = new Vector2(0, 20);
        panelRect.sizeDelta = new Vector2(600, 150);

        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.8f);

        // 创建名字文本
        GameObject nameObj = new GameObject("NameText");
        nameObj.transform.SetParent(panel.transform);
        Text nameText = nameObj.AddComponent<Text>();
        nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        nameText.fontSize = 20;
        nameText.color = Color.yellow;

        RectTransform nameRect = nameObj.GetComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0, 1);
        nameRect.anchorMax = new Vector2(0, 1);
        nameRect.pivot = new Vector2(0, 1);
        nameRect.anchoredPosition = new Vector2(10, -10);
        nameRect.sizeDelta = new Vector2(200, 30);

        // 创建内容文本
        GameObject contentObj = new GameObject("ContentText");
        contentObj.transform.SetParent(panel.transform);
        Text contentText = contentObj.AddComponent<Text>();
        contentText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        contentText.fontSize = 16;
        contentText.color = Color.white;

        RectTransform contentRect = contentObj.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0, 0);
        contentRect.anchorMax = new Vector2(1, 1);
        contentRect.pivot = new Vector2(0.5f, 0.5f);
        contentRect.anchoredPosition = new Vector2(0, -20);
        contentRect.sizeDelta = new Vector2(-20, -50);

        // 添加对话系统
        SimpleDialog dialog = canvasObj.AddComponent<SimpleDialog>();
        dialog.dialogPanel = panel;
        dialog.nameText = nameText;
        dialog.contentText = contentText;

        // 默认隐藏
        panel.SetActive(false);
    }

    //================================================================================
    // 创建精灵
    //================================================================================
    void CreateSprite(SpriteRenderer sr, float size)
    {
        Texture2D tex = new Texture2D(2, 2);
        tex.SetPixel(0, 0, Color.white);
        tex.SetPixel(1, 0, Color.white);
        tex.SetPixel(0, 1, Color.white);
        tex.SetPixel(1, 1, Color.white);
        tex.Apply();

        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 1);
        sr.sprite = sprite;
        sr.transform.localScale = Vector3.one * size;
    }
}
