using UnityEngine;

public class catScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public int jumpStrenth;
    public LogicScript logic;
    public AudioSource jumpSound;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true && logic.isAlive == true)
        {
            myRigidbody.linearVelocity = Vector2.up * jumpStrenth;
            jumpSound.Play();
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        logic.isAlive = false;

    }
}
