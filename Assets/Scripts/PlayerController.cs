using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using Unity.VisualScripting;
using System.Collections;
public class PlayerController : MonoBehaviour
{
    [SerializeField] int requiredCount = 8;
    private Rigidbody rb;
    private int count;
    private float movementX;
    private float movementY;
    public float speed = 0;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        winTextObject.SetActive(false);
    }
    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }
    void OnMove (InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }
    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();
        if (count == requiredCount)
        {
            winTextObject.SetActive (true);
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            LevelMaintain.levelNumber += 1;
            StartCoroutine(ToNextLevel());
            foreach (GameObject e in enemies)
            {
                Destroy(e);
            }
        }
    }
    void OnTriggerEnter(Collider other)
    {
      if (other.gameObject.CompareTag("Pickup"))
        {

            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText();
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
           
        }
        if (collision.gameObject.CompareTag("Level Done"))
        {
            LevelMaintain.levelNumber += 1;
            SceneManager.LoadScene(LevelMaintain.levelNumber);
        }
        if (collision.gameObject.CompareTag("Boost"))
        {
            if (speed != 0)
            {
                speed = 20;
            }
        }
        if (collision.gameObject.CompareTag("Slow"))
        {
            if (speed != 0)
            {
                speed = 4;
            } 
           
        }
        if (!collision.gameObject.CompareTag("Boost") && !collision.gameObject.CompareTag("Slow"))
        {
            speed = 10;
        }

    }

    IEnumerator ToNextLevel()
    {
        
        yield return new WaitForSeconds(2);
        int next = LevelMaintain.levelNumber;

        if (next < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(next);

        }
        else
        {
            SceneManager.LoadScene(0);
        }


    }
}
