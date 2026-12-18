using UnityEngine;

public class cameramov : MonoBehaviour
{
    public float sen = 2;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            float mouseX = Input.GetAxis("Mouse X") * sen;
			float mouseY = Input.GetAxis("Mouse Y") * sen;

            transform.Rotate(Vector3.up, mouseX, Space.World);
            transform.Rotate(Vector3.right, -mouseY, Space.Self);
		}
	}
}
