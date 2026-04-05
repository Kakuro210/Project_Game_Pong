using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class PongGameUI : MonoBehaviour
{

    GameManager manager;
    [SerializeField] TextMeshProUGUI playerScoreLabel;
    [SerializeField] TextMeshProUGUI opponentScoreLabel;
    [SerializeField] TextMeshProUGUI instructionLabel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindAnyObjectByType<GameManager>();

    }


     private void OnEnable() {
        if (manager == null) {
            manager = FindAnyObjectByType<GameManager>();
        }

        manager.playerWin.AddListener(UpdatePlayerScore);
        manager.opponentWin.AddListener(UpdateOpponentScore);
        manager.startGame.AddListener(StartGameUIOperation);
        manager.finishGame.AddListener(GameFinishedUIOperation);
    }

     private void OnDisable() {
        manager.playerWin.RemoveListener(UpdatePlayerScore);
        manager.opponentWin.RemoveListener(UpdateOpponentScore);
        manager.startGame.RemoveListener(StartGameUIOperation);
        manager.finishGame.RemoveListener(GameFinishedUIOperation);
    }

     void StartGameUIOperation(){
        instructionLabel.gameObject.SetActive(false);
        playerScoreLabel.SetText(manager.playerScore.ToString());
        opponentScoreLabel.SetText(manager.opponentScore.ToString());
        Debug.Log("Ini Start");
    }

    void GameFinishedUIOperation(){
        if (manager.playerScore == 11) {
            instructionLabel.SetText("You win!\nPress Space to restart the game.");
            Debug.Log("Ini Finish");
        }
        else{
             instructionLabel.SetText("You lose...\nPress Space to restart the game.");
             Debug.Log("Ini Finish");
        }
        instructionLabel.gameObject.SetActive(true);
    }

     void UpdatePlayerScore() {
        StartCoroutine(WaitForEventBeforeUpdatingPlayerScore());
        Debug.Log("Ini Update Score");
    }

    IEnumerator WaitForEventBeforeUpdatingPlayerScore() {
        yield return new WaitForSeconds(0.1f);
        playerScoreLabel.SetText(manager.playerScore.ToString());
    }

     void UpdateOpponentScore() {
        StartCoroutine(WaitForEventBeforeUpdatingOpponentScore());
        Debug.Log("Ini Update Opponent Score");
    }

    IEnumerator WaitForEventBeforeUpdatingOpponentScore() {
        yield return new WaitForSeconds(0.1f);
        opponentScoreLabel.SetText(manager.opponentScore.ToString());
    }


}
