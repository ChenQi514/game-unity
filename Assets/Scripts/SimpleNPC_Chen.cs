using UnityEngine;

//================================================================================
// 简化版NPC - 带对话和交互提示
//================================================================================
[RequireComponent(typeof(InteractionPrompt))]
public class SimpleNPC_Chen : MonoBehaviour
{
    [Header("NPC信息")]
    public string npcName = "守夜人老陈";
    
    [Header("对话内容")]
    public string[] dialogs = new string[]
    {
        "又是一个不睡觉的学生……",
        "这大半夜的，拉坯房那边邪门得很。",
        "七年前那事儿之后，我就没见那间教室的灯亮过。"
    };

    [Header("颜色")]
    public Color npcColor = new Color(0.2f, 0.8f, 0.2f);  // 绿色

    void Start()
    {
        // 设置颜色
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = npcColor;
        }

        // 确保有碰撞体
        CircleCollider2D col = GetComponent<CircleCollider2D>();
        if (col == null)
        {
            col = gameObject.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 2f;
        }
    }

    void Update()
    {
        // 检测交互
        InteractionPrompt prompt = GetComponent<InteractionPrompt>();
        if (prompt != null && prompt.IsPlayerNearby())
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                StartDialog();
            }
        }
    }

    void StartDialog()
    {
        SimpleDialog dialog = FindObjectOfType<SimpleDialog>();
        if (dialog != null)
        {
            dialog.StartDialog(npcName, dialogs);
        }
        else
        {
            Debug.Log($"[{npcName}] {dialogs[0]}");
        }
    }
}
