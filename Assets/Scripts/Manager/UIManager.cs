using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{   
    public static UIManager instance;
    [Header("Component")]
    [SerializeField]Slider playerHealth;
    [SerializeField]TMP_Text playerHealthValueTxt;
    [SerializeField]Slider enemyHealth;
    [SerializeField]TMP_Text enemyHealthValueTxt;

    [Header("References")]
    [SerializeField]Button playBtn;
    [SerializeField]Button quitBtn;
    [SerializeField]GameObject menuPanel;
    [SerializeField]GameObject gameHudPanel;
    [SerializeField]GameObject gameOverPanel;
    [SerializeField]Image winnerImage;
    [SerializeField]Sprite playerWinSprite;
    [SerializeField] Sprite enemyWinSprite;
    [SerializeField]TMP_Text winnerText;
    [SerializeField]GameObject fightImage;

    void Awake()
    {
        instance=this;
        GameManager.OnGameStateChange+=ManageGameState;
    }
    void OnDisable()
    {
        GameManager.OnGameStateChange-=ManageGameState;
        
    }
    void Start()
    {
        playBtn.onClick.AddListener(OnPlayBtnClicked);
        quitBtn.onClick.AddListener(OnQuitBtnClicked);
    }

    public void UpdatePlayerHealth(float value,float maxHealth)
    {
        playerHealth.value = value / maxHealth;
        playerHealthValueTxt.text=  $"HP: {value}/{maxHealth}";
    }

    public void UpdateEnemyHealth(float value,float maxHealth)
    {
        enemyHealth.value=value/maxHealth;
        enemyHealthValueTxt.text=  $"HP: {value}/{maxHealth}";
    }

    public void ManageGameState(GameState state)
    {
        switch (state)
        {
            case GameState.Menu:
                menuPanel.SetActive(true);
                gameHudPanel.SetActive(false);
                gameOverPanel.SetActive(false);
                break;
            case GameState.Playing:
                menuPanel.SetActive(false);
                gameHudPanel.SetActive(true);
                gameOverPanel.SetActive(false);
                break;
            case GameState.GameOver:
                menuPanel.SetActive(false);
                gameHudPanel.SetActive(false);
                gameOverPanel.SetActive(true);
                break;

        }
    }

    public void ShowWiningScreen(bool isPlayer)
    {
        if (isPlayer)
        {
            winnerImage.sprite=playerWinSprite;
            winnerText.text="Player Wins";
        }
        else
        {
            winnerImage.sprite=enemyWinSprite;
            winnerText.text="Enemy Wins";

        }
    }
    public void OnReplayBtnClicked()
    {
        SceneManager.LoadScene(0);
       
    }
    public void OnPlayBtnClicked()
    {
        StartCoroutine(StartGame());
    }

    IEnumerator StartGame()
    {
        Time.timeScale=0f;
        fightImage.SetActive(true);
        SoundManager.instance.PlayStartGameClip();
        menuPanel.SetActive(false);
        yield return new WaitForSecondsRealtime(2f);
        fightImage.SetActive(false);
        GameManager.instance.ChangeGameState(GameState.Playing);
        Time.timeScale=1f;

    }
    public void OnQuitBtnClicked()
    {
        Application.Quit();
    }
}