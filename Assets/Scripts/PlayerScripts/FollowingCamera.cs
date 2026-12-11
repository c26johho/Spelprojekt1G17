using UnityEngine;

public class FollowingCamera : MonoBehaviour
{
    [SerializeField] private Transform tf;
    void Start()
    {
        transform.position = tf.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (tf.gameObject.activeSelf)
        {
            transform.position = tf.position;
        }
    }
}
