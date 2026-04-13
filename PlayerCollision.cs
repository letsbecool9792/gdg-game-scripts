using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
      if (collision.collider.tag == "Obstacle")
      {
        FindObjectOfType<GameManager>().EndGame();
      }
    }

    void OnTriggerEnter(Collider collider)
    {
      if (collider.tag == "Goal")
      {
        FindObjectOfType<GameManager>().WinGame();
      }
    }
}
