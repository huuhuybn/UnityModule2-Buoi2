using UnityEngine;

public class BallCrossController : MonoBehaviour
{
    public float speed = 15f;
    public int direction = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(direction);
    }

    // viet cau lenh ra sao de , di chuyen len 1 doan thi dao chieu ????
    // Update is called once per frame
    void Update()
    {
        if (transform.position.y < -5)
        {
            direction = 1;
        }

        if (transform.position.y > 5)
        {
            direction = -1;
        }
        transform.Translate(Vector3.up * direction * speed * Time.deltaTime);
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);
        transform.Rotate(0, 0, speed * Time.deltaTime);
    }
}
