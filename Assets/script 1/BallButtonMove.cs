using UnityEngine;

public class BallButtonMove : MonoBehaviour
{
    public float moveAmount = 0.5f;

    public void MoveLeft()
    {
        transform.position += Vector3.left * moveAmount;
    }

    public void MoveRight()
    {
        transform.position += Vector3.right * moveAmount;
    }

    public void MoveUp()
    {
        transform.position += Vector3.forward * moveAmount;
    }

    public void MoveDown()
    {
        transform.position += Vector3.back * moveAmount;
    }
}