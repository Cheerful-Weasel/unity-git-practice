using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public SpawnManager spawnManager;
    public ItemManager itemManager;
    public GameObject Cover;
    public Text BestScoreText, ScoreText, HealthText, Title, ButtonText;
    public Player player;
    private int score, best;
    private bool started;

    private ShooterRound campaign;

    void Start()
    {
        best = PlayerPrefs.GetInt("ShooterBest", 0);

        RefreshScore();
        campaign = player.GetComponent<ShooterRound>();
        if (campaign == null) OnClickStartButton();
    }

    void OnDestroy() { EventManager.EnemyDieEvent -= OnEnemyDie; }

    public void OnClickStartButton()
    {
        if (campaign != null)
        {
            if (campaign.Finished) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }
        if (started)
        {
            if (player == null) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }
        EventManager.EnemyDieEvent += OnEnemyDie;
        started = true;
        Cover.SetActive(false);
        player.GetComponent<PlayerController>().enabled = true;
        spawnManager.StartCoroutine(spawnManager.SpawnRandom());
        itemManager.SpawnRandom();
    }

    void Update()
    {
        if (campaign != null)
        {
            HealthText.text = $"HP {player.Health}";
            ScoreText.text = $"SCORE {campaign.Score}";
            if (campaign.Score > best)
            {
                best = campaign.Score;
                BestScoreText.text = "BEST " + best;
                PlayerPrefs.SetInt("ShooterBest", best);
            }
            if (campaign.Finished && !Cover.activeSelf)
            {
                PlayerPrefs.Save();
                Title.text = campaign.Victory ? "ALL STAGES CLEAR" : "GAME OVER";
                ButtonText.text = "RESTART";
                Cover.SetActive(true);
            }
            return;
        }
        if (player != null) HealthText.text = "HP " + player.Health;
        else if (started && !Cover.activeSelf)
        {
            spawnManager.StopAllCoroutines();
            itemManager.CancelInvoke();
            HealthText.text = "HP 0";
            Title.text = "GAME OVER";
            ButtonText.text = "RESTART";
            Cover.SetActive(true);
        }
    }

    public void OnEnemyDie()
    {
        if (!started || player == null) return;
        score++;
        if (score > best)
        {
            best = score;
            PlayerPrefs.SetInt("ShooterBest", best);
            PlayerPrefs.Save();
        }
        RefreshScore();
    }

    void RefreshScore()
    {
        ScoreText.text = "SCORE " + score;
        BestScoreText.text = "BEST " + best;
    }
}
