using System.Runtime.CompilerServices;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class Rocketship : MonoBehaviour
{
    [SerializeField] InputActionAsset inputActions;
    InputAction rocketMove;
    InputAction rotateRocket;
    Rigidbody rocketRB;
    AudioSource rocketAudio;
    [SerializeField] float thrustPower = 1000.0f;
    [SerializeField] float rotationSpeed = 50.0f;
    [SerializeField] float fuelConsumptionRate = 10.0f;
    [SerializeField] AudioClip rocketEngine;
    [SerializeField] AudioClip coinAudio;
    public int coins = 0;
    public float fuel = 100.0f;
    bool isGameOver = false;

    private void Awake()
    {
        rocketMove = InputSystem.actions.FindAction("Thruster");
        rotateRocket = InputSystem.actions.FindAction("RotateRocket");
        rocketRB = GetComponent<Rigidbody>();
        rocketAudio = GetComponent<AudioSource>();
    }
    private void OnEnable()
    {
        inputActions.FindActionMap("Player").Enable();
    }
    private void OnDisable()
    {
        inputActions.FindActionMap("Player").Disable();
    }

    private void Update()
    {
        if (!isGameOver && fuel > 0)
        {
            if (rocketMove.IsPressed())
            {
                rocketRB.freezeRotation = true;
                rocketRB.AddRelativeForce(Vector3.up * thrustPower * Time.deltaTime);
                fuel -= Time.deltaTime * fuelConsumptionRate;
                if (!rocketAudio.isPlaying)
                {
                    rocketAudio.PlayOneShot(rocketEngine, 1);
                }
                
            }
            else
            {
                rocketRB.freezeRotation = false;
                rocketAudio.Stop();
            }
            float Rotation = rotateRocket.ReadValue<float>();
            transform.Rotate(0.0f, 0.0f, Rotation * Time.deltaTime * rotationSpeed);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            isGameOver = true;
            StartCoroutine(DelayStart());
        }

        if (collision.gameObject.CompareTag("Finish"))
        {
            int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            } else
            {
                Debug.Log("Game Over...");
            }
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            StartCoroutine(DelayStart());
        }
    }

    IEnumerator DelayStart()
    {
        yield return new WaitForSeconds(1.0f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}