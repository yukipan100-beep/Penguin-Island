using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("パラメーター")]
    [SerializeField] float moveSpeed = 8f;
    [SerializeField] float gravity = -9.81f;
    [SerializeField] float jumpForce = 5f;
    [SerializeField] float rotationSpeed = 15f;

    [SerializeField] Transform itemSetPosition;

    CharacterController controller;
    SimpleAnimation simpleAnimation;

    Vector3 moveDirection = Vector3.zero;
    Vector2 input;
    Vector3 cameraMoveDirection; // カメラ基準の移動方向を保持

    GameObject holdItem; //取得範囲にあるアイテムを保持
    bool isHoldingItem = false; // アイテムを持っているかどうかのフラグ

    void Start()
    {
        //マウスカーソル非表示＆ロック
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        controller = GetComponent<CharacterController>();
        simpleAnimation = GetComponent<SimpleAnimation>();
    }

    void Update()
    {
        Move();
        Rotation();

        if (isHoldingItem && Input.GetKeyDown(KeyCode.F))
        {
            PickUpItem();
        }
    }

    private void Move()
    {
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        Vector3 cameraForward = Camera.main.transform.forward;
        Vector3 cameraRight = Camera.main.transform.right;

        cameraForward.y = 0;
        cameraRight.y = 0;

        cameraForward.Normalize();
        cameraRight.Normalize();

        cameraMoveDirection = Vector3.ClampMagnitude(cameraForward * input.y + cameraRight * input.x, 1f);

        //地面判定
        if (controller.isGrounded)
        {
            if (moveDirection.y < 0)
            {
                moveDirection.y = -2f;
            }

            if (cameraMoveDirection.magnitude > 0.01f)
            {
                simpleAnimation["Walk"].speed = 3;
                simpleAnimation.Play("Walk");
            }
            else
            {
                simpleAnimation.Play("Idle");
            }

            //ジャンプ処理
            if (Input.GetKeyDown(KeyCode.Space))
            {
                moveDirection.y = jumpForce;
                simpleAnimation.Play("Jump");
            }
        }

        moveDirection.y += gravity * Time.deltaTime;

        Vector3 finalMovement = (cameraMoveDirection * moveSpeed) + (Vector3.up * moveDirection.y);
        controller.Move(finalMovement * Time.deltaTime);
    }

    void Rotation()
    {
        if (cameraMoveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(cameraMoveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }
    }

    /// <summary>
    /// アイテムを拾う処理
    /// </summary>
    void PickUpItem()
    {
        holdItem.transform.SetParent(itemSetPosition);
        holdItem.gameObject.transform.localPosition = Vector3.zero;

        Debug.Log(holdItem.name + "を拾いました");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            isHoldingItem = true;
            holdItem = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            isHoldingItem = false;
            holdItem = null;
        }
    }
}