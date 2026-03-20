using UnityEngine;

public class MoveLeftExam03 : MonoBehaviour
{
    public float speed = 10f;
    public float currentSpeed = 0f;

    private float leftBound = -15;

    private PlayerControllerExam04 playerController;

    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<PlayerControllerExam04>();
        currentSpeed = speed;

        
    }

    // Update is called once per frame
    void Update()
    {
        if (!playerController.gameOver)
        {

            transform.Translate(Vector3.left * Time.deltaTime * currentSpeed);
        }

        if (transform.position.x < leftBound && gameObject.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }


    }

}
