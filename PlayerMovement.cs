using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveForce = 10f;
    public Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Vector3 force = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
            force += new Vector3(0, 0, 2);
        if (Input.GetKey(KeyCode.S))
            force += new Vector3(0, 0, -2);
        if (Input.GetKey(KeyCode.A))
            force += new Vector3(-2, 0, 0);
        if (Input.GetKey(KeyCode.D))
            force += new Vector3(2, 0, 0);

        rb.AddForce(force * moveForce);

        if (rb.position.y < -5f)
        {
            FindObjectOfType<GameManager>().EndGame();
        }

        if(Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(new Vector3(0, 5, 0), ForceMode.Impulse);
        }
    }
}
