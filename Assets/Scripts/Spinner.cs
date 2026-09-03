using UnityEngine;

public class Spinner : MonoBehaviour
{
    public void SpinLeft()
    {
        transform.Rotate(0, 0, 80 * Time.deltaTime);
    }

    public void SpinRight()
    {
        transform.Rotate(0, 0, -80 * Time.deltaTime);
    }
}