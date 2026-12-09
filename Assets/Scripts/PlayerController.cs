using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("パラメーター")]
    [SerializeField] float moveSpeed = 8f;
    [SerializeField] float gravity = -9.81f;
    [SerializeField] float jumpForce = 5f;
    [SerializeField] float rotationSpeed = 720f; // RotateTowardsは「度/秒」なので大きめの値にする

    CharacterController controller;
    SimpleAnimation simpleAnimation;

    Vector3 moveDirection = Vector3.zero;
    Vector2 input;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        simpleAnimation = GetComponent<SimpleAnimation>();
    }

    void Update()
    {
        input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

        Move();
        Rotation();
    }

    private void Move()
    {
        if (controller.isGrounded)
        {
            // 接地中の落下速度をリセット
            if (moveDirection.y < 0)
            {
                moveDirection.y = -2f;
            }

            // 取得済みの input を使い、TransformDirection は使わない
            Vector3 move = new Vector3(input.x, 0, input.y).normalized * moveSpeed;
            moveDirection.x = move.x;
            moveDirection.z = move.z;

            if(move.magnitude > 0.01f)
            {
                simpleAnimation["Walk"].speed = 3;
                simpleAnimation.Play("Walk");
            }
            else
            {
                simpleAnimation.Play("Idle");
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                moveDirection.y = jumpForce;

                simpleAnimation.Play("Jump");
            }
        }

        moveDirection.y += gravity * Time.deltaTime;
        controller.Move(moveDirection * Time.deltaTime);

        
    }

    void Rotation()
    {
        Vector3 direction = new Vector3(input.x, 0, input.y);

        if(direction.sqrMagnitude > 0.01f)
        {
            transform.forward = Vector3.Slerp(transform.forward, direction.normalized, Time.deltaTime * rotationSpeed);
        }

    }
}