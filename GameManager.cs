using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
  public GameObject UI;
  public TMP_Text resultText;

  public PlayerMovement playerMovement;

  public AudioSource audioSource;
  
  public void EndGame()
  {
    Debug.Log("Game Over");
    audioSource.Play();
    resultText.text = "Game Over!";
    UI.SetActive(true);
    playerMovement.enabled = false;
  }

  public void WinGame()
  {
    Debug.Log("You Win!");
    resultText.text = "You Win!";
    UI.SetActive(true);
    playerMovement.enabled = false;
  }

  public void Restart()
  {
    Debug.Log("Restarting Game...");
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
  }
}
