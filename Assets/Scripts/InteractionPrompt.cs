using UnityEngine;

//================================================================================
// 交互提示 - 靠近可交互物体时显示提示
//================================================================================
public class InteractionPrompt : MonoBehaviour
{
    [Header("提示设置")]
    public string promptText = "按 E 交互";  // 提示文字
    public float promptOffset = 1.5f;        // 提示在头顶的高度

    private bool isPlayerNearby = false;
    private GameObject promptObj;            // 提示物体
    private TextMesh promptTextMesh;         // 3D文字

    void Start()
    {
        CreatePrompt();
    }

    //================================================================================
    // 创建3D提示文字
    //================================================================================
    void CreatePrompt()
    {
        // 创建提示物体
        promptObj = new GameObject("Prompt");
        promptObj.transform.SetParent(transform);
        promptObj.transform.localPosition = new Vector3(0, promptOffset, 0);

        // 添加3D文字
        promptTextMesh = promptObj.AddComponent<TextMesh>();
        promptTextMesh.text = promptText;
        promptTextMesh.fontSize = 20;
        promptTextMesh.characterSize = 0.1f;
        promptTextMesh.anchor = TextAnchor.MiddleCenter;
        promptTextMesh.color = Color.yellow;

        // 默认隐藏
        promptObj.SetActive(false);
    }

    //================================================================================
    // 玩家进入范围
    //================================================================================
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            ShowPrompt();
        }
    }

    //================================================================================
    // 玩家离开范围
    //================================================================================
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            HidePrompt();
        }
    }

    //================================================================================
    // 显示提示
    //================================================================================
    void ShowPrompt()
    {
        if (promptObj != null)
        {
            promptObj.SetActive(true);
        }
    }

    //================================================================================
    // 隐藏提示
    //================================================================================
    void HidePrompt()
    {
        if (promptObj != null)
        {
            promptObj.SetActive(false);
        }
    }

    //================================================================================
    // 玩家是否在附近
    //================================================================================
    public bool IsPlayerNearby()
    {
        return isPlayerNearby;
    }

    //================================================================================
    // 在编辑器中显示范围
    //================================================================================
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 2f);
    }
}
