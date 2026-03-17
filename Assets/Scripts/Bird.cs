using UnityEngine;

public class Bird : MonoBehaviour
{
    public float flyforce;
    private Rigidbody2D rb2d;
    public GameOver game;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Fly();
    }
    void Fly()
    {
        if (Input.GetMouseButtonDown(0))
        {
            rb2d.linearVelocity = Vector2.up * flyforce;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        game.GameOverActive();
    }
}
