
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Title,
        Observation,
        Answer,
        Result
    }

    [Header("各Panel")]
    [SerializeField] private GameObject titlePanel;
    [SerializeField] private GameObject observationPanel;
    [SerializeField] private GameObject answerPanel;
    [SerializeField] private GameObject resultPanel;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("リザルトUI")]
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private TextMeshProUGUI correctRoomText;

    [Header("各Manager")]
    [SerializeField] private RoomGenerator roomGenerator;
    [SerializeField] private CameraManager cameraManager;

    [Header("ゲーム設定")]
    [SerializeField] private float observationTime = 30f;

    private float remainingTime;

    public GameState CurrentState { get; private set; }

    private void Start()
    {
        ShowTitle();
    }

    private void Update()
    {
        if (CurrentState != GameState.Observation)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            StartAnswerPhase();
        }

        UpdateTimer();
    }

    // タイトル画面
    public void ShowTitle()
    {
        CurrentState = GameState.Title;

        titlePanel.SetActive(true);
        observationPanel.SetActive(false);
        answerPanel.SetActive(false);
        resultPanel.SetActive(false);

        cameraManager.SetObservationMode(false);
    }

    // ゲーム開始
    public void StartGame()
    {
        CurrentState = GameState.Observation;

        titlePanel.SetActive(false);
        observationPanel.SetActive(true);
        answerPanel.SetActive(false);
        resultPanel.SetActive(false);

        roomGenerator.GenerateRooms();

        remainingTime = observationTime;
        UpdateTimer();

        cameraManager.SetObservationMode(true);
    }

    // 回答フェーズ
    public void StartAnswerPhase()
    {
        if (CurrentState != GameState.Observation)
            return;

        CurrentState = GameState.Answer;

        cameraManager.SetObservationMode(false);

        observationPanel.SetActive(false);
        answerPanel.SetActive(true);
    }

    // 結果表示
    public void ShowResult(bool isCorrect, int correctRoomNumber)
    {
        CurrentState = GameState.Result;

        cameraManager.SetObservationMode(false);

        observationPanel.SetActive(false);
        answerPanel.SetActive(false);
        resultPanel.SetActive(true);

        if (isCorrect)
        {
            resultText.text = "CORRECT!";
        }
        else
        {
            resultText.text = "INCORRECT...";
        }

        correctRoomText.text = "正解の部屋：ROOM " + correctRoomNumber;
    }

    // タイマー表示
    private void UpdateTimer()
    {
        int seconds = Mathf.CeilToInt(remainingTime);
        timerText.text = "TIME\n" + seconds.ToString("00");
    }

    // リトライ
    public void Retry()
    {
        StartGame();
    }

    // タイトルへ戻る
    public void ReturnTitle()
    {
        ShowTitle();
    }

    //ゲームを終了する
    public void QuitGame()
    {
        #if UNITY_EDITOR
        // Unityエディターでの動作
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        // 実際のゲーム終了処理
        Application.Quit();
        #endif
    }
}
