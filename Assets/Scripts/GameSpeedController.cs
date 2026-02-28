using UnityEngine;
using TMPro;

public class GameSpeedController : MonoBehaviour
{
    public static GameSpeedController Instance;

    [Header("Speed Settings")]
    public float currentSpeed = 5f;
    public float speedIncreasePerSecond = 0.1f;
    public float maxSpeed = 25f;

    [Header("Score Settings")]
    public float score;                        
    public float scoreMultiplier = 1f;         
    [SerializeField] private TMP_Text scoreText;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
  
        if (scoreText == null)
        {
            GameObject go = GameObject.Find("MainCanvas/ScorePanel/Text");
            if (go != null)
                scoreText = go.GetComponent<TMP_Text>();
        }

        UpdateScoreText();
    }

    void Update()
    {

        currentSpeed = Mathf.Min(
            currentSpeed + speedIncreasePerSecond * Time.deltaTime,
            maxSpeed
        );


        score += currentSpeed * scoreMultiplier * Time.deltaTime;

        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + Mathf.FloorToInt(score).ToString();
    }
}