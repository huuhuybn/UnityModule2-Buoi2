using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Transform playerTransform;
    private SpriteRenderer playerSpriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // anh xa tu gameObject hien tai
        playerTransform = gameObject.GetComponent<Transform>();
        playerSpriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }
    // chu y bien nay la public
    public float speed = 15f;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            // deltaTime : là khoảng thời gian giữa 2 frame 
            playerTransform.Translate(Vector3.left * speed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.D))
        {
            playerTransform.Translate(Vector3.right * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.W))
        {
            // deltaTime : là khoảng thời gian giữa 2 frame 
            playerTransform.Translate(Vector3.up * speed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.S))
        {
            playerTransform.Translate(Vector3.down * speed * Time.deltaTime);
        }
    }

    // duoc goi vao khi co va cham xay ra
    private void OnCollisionEnter2D(Collision2D other)
    {
       Debug.Log(other.gameObject.name); // cham vao doi tuong nao 
       Debug.Log(other.gameObject.tag);// the? cua doi tuong cham vao player
       if (other.gameObject.tag.Equals("ball"))
       {
           // reset ve vi tri x,y
           transform.position = new Vector2(-11,0);
       }
       if (other.gameObject.tag.Equals("target"))
       {
           GameObject vic = GameObject.FindGameObjectWithTag("vic");
           vic.transform.position = new Vector2(0,0);
       }
    }
}
