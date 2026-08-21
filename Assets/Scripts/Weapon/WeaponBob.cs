using UnityEngine;

public class WeaponBob : MonoBehaviour
{
    public CharacterController controller;

    public float speed = 8f;
    public float amount = 0.04f;

    Vector3 startPos;
    float timer;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        if (controller.velocity.magnitude > 0.2f && controller.isGrounded)
        {
            timer += Time.deltaTime * speed;

            Vector3 pos = startPos;

            pos.y += Mathf.Sin(timer) * amount;
            pos.x += Mathf.Cos(timer * 0.5f) * amount * 0.5f;

            transform.localPosition = pos;
        }
        else
        {
            timer = 0;

            transform.localPosition =
                Vector3.Lerp(transform.localPosition,
                             startPos,
                             Time.deltaTime * 8);
        }
    }
}