using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    Rigidbody2D rb;

    public float force;

    bool moved;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        moved = false;
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0) && !moved && GameManager.instance.gameStarted)
        {
            moved = true;

            transform.SetParent (null);
            rb.isKinematic = false;
            rb.AddForce(new Vector2(Random.Range(-force, force), force), ForceMode2D.Impulse);
        }

        if(transform.position.y < -5f)
        {
            GameManager.instance.GameOver();
            Debug.Log("GameOver");
            moved = false;
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Paddle")
        {
            rb.velocity = new Vector2(Random.Range(-force,force), force);
        }
        if(collision.gameObject.tag == "Brick")
        {
            Destroy(collision.gameObject);
            BrickSpawner.instance.spawnedBricks.Remove(collision.gameObject);
            ScoreManager.instance.UpdateScore();
        }
    }
}
