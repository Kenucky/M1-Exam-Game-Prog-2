using UnityEngine;

public class PaddleController : MonoBehaviour
{
    public float moveSpeed = 12f;
    public float xLimit = 4f; //left and right movement
    public float yLimit = 2f; //up and down movement

    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
        float moveY = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;

        transform.Translate(moveX, moveY, 0);

        float clampedX = Mathf.Clamp(transform.position.x, -xLimit, xLimit);
        float clampedY = Mathf.Clamp(transform.position.y, -yLimit, yLimit);

        transform.position = new Vector3(clampedX, clampedY, transform.position.z); //restrict play area

    }
}
