using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerExam04 : MonoBehaviour
{
    public float jumpForce;
    public float gravityModifier;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;

    public AudioClip jumpSfx;
    public AudioClip crashSfx;

    private Rigidbody rb;
    private InputAction jumpAction;


    private Animator playerAnim;
    private AudioSource playerAudio;
    public int jumpStore;

    public int playerHp = 3;
    public int playerCurrentHP = 0;

    public bool gameOver = false;


    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCurrentHP = playerHp;

        Physics.gravity *= gravityModifier;

        jumpAction = InputSystem.actions.FindAction("Jump");

        gameOver = false;

        jumpStore = 2;
    }

    // Update is called once per frame
    void Update()
    {
        if (jumpAction.triggered && !gameOver)
        {
            if (jumpStore > 0)
            {
                rb.AddForce(jumpForce * Vector3.up, ForceMode.Impulse);
                playerAnim.SetTrigger("Jump_trig");
                dirtParticle.Stop();
                playerAudio.PlayOneShot(jumpSfx);

                jumpStore--;
            }
            else
                Debug.Log("can't double jump");
            
        }

        

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            
            dirtParticle.Play();
            jumpStore = 2;
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (playerCurrentHP > 0)
            {
                explosionParticle.Play();
                playerAudio.PlayOneShot(crashSfx);
                playerCurrentHP--;
                Destroy(collision.gameObject);
                Debug.Log("Hit!");
            }

            else if (!gameOver && playerCurrentHP !<= 0)
            {
                gameOver = true;
                playerAnim.SetBool("Death_b", true);
                playerAnim.SetInteger("DeathType_int", 1);
                explosionParticle.Play();
                dirtParticle.Stop();
                playerAudio.PlayOneShot(crashSfx);
                Debug.Log("Game Over!");
            }
            
            
        }
    }

    

    

}