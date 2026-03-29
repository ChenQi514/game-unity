using UnityEngine;
using UnityEngine.UI;
using System.Collections;

//================================================================================
// 简单对话系统 - 使用Unity原生UI
//================================================================================
public class SimpleDialog : MonoBehaviour
{
    [Header("UI组件")]
    public GameObject dialogPanel;      // 对话框面板
    public Text nameText;               // NPC名字文本
    public Text contentText;            // 对话内容文本
    public Button nextButton;           // 下一句按钮
    public Button[] optionButtons;      // 选项按钮（3个）

    [Header("设置")]
    public float typingSpeed = 0.05f;   // 打字速度
    public KeyCode skipKey = KeyCode.Space;  // 跳过键
    public KeyCode nextKey = KeyCode.E;      // 下一句键

    // 私有变量
    private Queue<string> dialogQueue = new Queue<string>();
    private bool isTyping = false;
    private bool isDialogActive = false;
    private string currentNPCName = "";
    private System.Action<int> onOptionSelected;

    void Start()
    {
        // 隐藏对话框
        if (dialogPanel != null)
        {
            dialogPanel.SetActive(false);
        }

        // 隐藏选项按钮
        HideOptions();

        // 绑定按钮事件
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(OnNextClick);
        }

        for (int i = 0; i < optionButtons.Length; i++)
        {
            int index = i;
            if (optionButtons[i] != null)
            {
                optionButtons[i].onClick.AddListener(() => OnOptionClick(index));
            }
        }
    }

    void Update()
    {
        if (!isDialogActive) return;

        // 按键控制
        if (Input.GetKeyDown(nextKey) || Input.GetKeyDown(skipKey))
        {
            if (isTyping)
            {
                SkipTyping();
            }
            else
            {
                OnNextClick();
            }
        }
    }

    //================================================================================
    // 开始对话
    //================================================================================
    public void StartDialog(string npcName, string[] dialogs)
    {
        isDialogActive = true;
        currentNPCName = npcName;

        // 显示对话框
        if (dialogPanel != null)
        {
            dialogPanel.SetActive(true);
        }

        // 设置名字
        if (nameText != null)
        {
            nameText.text = npcName;
        }

        // 清空并添加对话
        dialogQueue.Clear();
        foreach (var dialog in dialogs)
        {
            dialogQueue.Enqueue(dialog);
        }

        // 暂停游戏
        Time.timeScale = 0f;

        // 显示下一句
        ShowNextDialog();
    }

    //================================================================================
    // 显示下一句
    //================================================================================
    void ShowNextDialog()
    {
        if (dialogQueue.Count > 0)
        {
            string text = dialogQueue.Dequeue();
            StartCoroutine(TypeText(text));
        }
        else
        {
            EndDialog();
        }
    }

    //================================================================================
    // 打字机效果
    //================================================================================
    IEnumerator TypeText(string text)
    {
        isTyping = true;

        if (contentText != null)
        {
            contentText.text = "";

            foreach (char c in text)
            {
                contentText.text += c;
                yield return new WaitForSecondsRealtime(typingSpeed);
            }
        }

        isTyping = false;
    }

    //================================================================================
    // 跳过打字
    //================================================================================
    void SkipTyping()
    {
        StopAllCoroutines();
        isTyping = false;

        // 显示完整文本
        if (dialogQueue.Count > 0)
        {
            // 获取当前应该显示的文本（需要改进）
        }
    }

    //================================================================================
    // 下一句按钮点击
    //================================================================================
    void OnNextClick()
    {
        if (isTyping)
        {
            SkipTyping();
        }
        else
        {
            ShowNextDialog();
        }
    }

    //================================================================================
    // 结束对话
    //================================================================================
    public void EndDialog()
    {
        isDialogActive = false;

        if (dialogPanel != null)
        {
            dialogPanel.SetActive(false);
        }

        // 恢复游戏
        Time.timeScale = 1f;
    }

    //================================================================================
    // 显示选项
    //================================================================================
    public void ShowOptions(string[] options, System.Action<int> callback)
    {
        onOptionSelected = callback;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            if (i < options.Length && optionButtons[i] != null)
            {
                optionButtons[i].gameObject.SetActive(true);
                Text btnText = optionButtons[i].GetComponentInChildren<Text>();
                if (btnText != null)
                {
                    btnText.text = options[i];
                }
            }
            else if (optionButtons[i] != null)
            {
                optionButtons[i].gameObject.SetActive(false);
            }
        }
    }

    //================================================================================
    // 隐藏选项
    //================================================================================
    void HideOptions()
    {
        foreach (var btn in optionButtons)
        {
            if (btn != null)
            {
                btn.gameObject.SetActive(false);
            }
        }
    }

    //================================================================================
    // 选项按钮点击
    //================================================================================
    void OnOptionClick(int index)
    {
        HideOptions();
        onOptionSelected?.Invoke(index);
    }

    //================================================================================
    // 是否正在对话
    //================================================================================
    public bool IsDialogActive()
    {
        return isDialogActive;
    }
}
