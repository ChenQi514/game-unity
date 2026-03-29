using UnityEngine;

public class SimpleNPC_Zhen : MonoBehaviour
{
    public string npcName = "清洁工阿珍";
    
    public string[] dialogs = new string[]
    {
        "你是来找东西的？",
        "我在这儿干了十五年，这楼里哪儿有老鼠洞我都知道。",
        "不过……信息是要付费的。"
    };

    public Color npcColor = new Color(0.6f, 0.4f, 0.8f);  // 紫色

    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = npcColor;
        }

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
    }
}
