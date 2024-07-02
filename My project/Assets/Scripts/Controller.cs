using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controller : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] float speed;
    [SerializeField] float maxX = 2.4f;

    bool first = true;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Application.platform == RuntimePlatform.Android)
        {
            if (Input.touchCount > 0)
            {
                if (Input.GetTouch(0).phase == TouchPhase.Began && !first)
                {
                    Vector3 position = Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position);

                    if (position.x > 0)
                        Right();
                    else
                    {
                        Left();
                    }

                    Vector3 pos = transform.position;
                    pos.x = Mathf.Clamp(pos.x, -maxX, maxX);
                    transform.position = pos;
                }
                first = false;
            }
            else
            {
                Stop();
            }
            
        }
        else
        {
            float horizontal = Input.GetAxis("Horizontal");

            if (horizontal == 0)
                Stop();
            else if (horizontal > 0)
                Right();
            else
            {
                Left();
            }

            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, -maxX, maxX);
            transform.position = pos;
        }
            
        
    }

    void Left()
    {
        if(GameManager.instance.gameStarted)
        rb.velocity = new Vector2(-speed, 0f);
    }

    void Right()
    {
        if (GameManager.instance.gameStarted)
            rb.velocity = new Vector2(speed, 0f);
    }

    void Stop()
    {
        rb.velocity = Vector2.zero;
    }
}
