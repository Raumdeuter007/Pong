using System.Collections;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int player_score = 0, computer_score = 0;
    public TextMeshProUGUI player_sc, computer_sc;
    public Ball ball;
    public Paddle pl, comp;
    public void PlayerScores()
    {
        player_score++;
        player_sc.text = player_score.ToString();
        StartCoroutine(ResetBall());
    }
    public void ComputerScores()
    {
        computer_score++;
        computer_sc.text = computer_score.ToString();
        StartCoroutine(ResetBall());
    }
    public IEnumerator ResetBall()
    {
        ball.ResetPos();
        comp.ResetPos();
        pl.ResetPos();
        yield return new WaitForSeconds(1f);
        ball.AddStartForce();
    }
}
