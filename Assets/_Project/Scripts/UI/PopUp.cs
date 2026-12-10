using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopUp : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subTitleText;
    [SerializeField] private TMP_Text subTitleValueText;
    [SerializeField] private TMP_Text playerLivesValueText;
    [SerializeField] private Button closeBtn;
    [SerializeField] private Button restartBtn;

    private void Awake()
    {
        closeBtn.onClick.AddListener(Hide);
        restartBtn.onClick.AddListener(RestartGame);
    }

    public void Show(string title, string subTitle, string subTitleValue, string playerLivesValue)
    {
        titleText.text = title;
        subTitleText.text = subTitle;
        subTitleValueText.text = subTitleValue;
        playerLivesValueText.text = playerLivesValue;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void RestartGame()
    {
        GameManager.Instance.Restart();
    }
}