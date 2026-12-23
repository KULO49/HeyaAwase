
using UnityEngine;

public class AnswerManager : MonoBehaviour
{
    [Header("各Manager")]
    [SerializeField] private RoomGenerator roomGenerator;
    [SerializeField] private GameManager gameManager;

    // 回答を受け取る
    public void AnswerRoom(int roomNumber)
    {
        // 回答フェーズ以外では処理しない
        if (gameManager.CurrentState != GameManager.GameState.Answer)
            return;

        // 部屋番号の確認
        if (roomNumber < 1 || roomNumber > 4)
            return;

        // 正解の部屋番号を取得
        int correctRoom = roomGenerator.CorrectRoomNumber;

        // 正誤判定
        bool isCorrect = (roomNumber == correctRoom);

        Debug.Log("選択した部屋：" + roomNumber);
        Debug.Log("正解の部屋：" + correctRoom);
        Debug.Log(isCorrect ? "正解！" : "不正解");

        // 結果画面へ
        gameManager.ShowResult(isCorrect, correctRoom);
    }

    // 各ボタンから呼び出す関数
    public void AnswerRoom1()
    {
        AnswerRoom(1);
    }

    public void AnswerRoom2()
    {
        AnswerRoom(2);
    }

    public void AnswerRoom3()
    {
        AnswerRoom(3);
    }

    public void AnswerRoom4()
    {
        AnswerRoom(4);
    }
}
