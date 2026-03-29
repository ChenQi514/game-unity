using UnityEngine;

public class SimpleNPC_Yang : MonoBehaviour
{
    public string npcName = "陶艺助教小杨";
    
    public string[] dialogs = new string[]
    {
        "别挡光。",
        "你是新来的？这个点了还来教室……",
        "你是来查那件事的？"
    };

    public Color npcColor = new Color(1f, 0.8f, 0f);  // 黄色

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
