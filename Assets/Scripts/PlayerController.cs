using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("パラメーター")]
    [SerializeField] float moveSpeed = 8f;
    [SerializeField] float gravity = -9.81f;
    [SerializeField] float jumpForce = 5f;
    [SerializeField] float rotationSpeed = 15f;

    [SerializeField] Transform itemSetPosition;
    [SerializeField] GameObject interactionUI;
    [SerializeField] Text promptText;
 
    public Stick CurrentStick { get; private set; }

    //今範囲内にあるインタラクション対象
    IInteractable currentTarget;

    CharacterController controller;
    SimpleAnimation simpleAnimation;

    Vector3 moveDirection = Vector3.zero;
    Vector2 input;
    Vector3 cameraMoveDirection; // カメラ基準の移動方向を保持

    void Start()
    {
        //マウスカーソル非表示＆ロック
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        controller = GetComponent<CharacterController>();
        simpleAnimation = GetComponent<SimpleAnimation>();

        interactionUI.SetActive(false);
    }

    void Update()
    {
        Move();
        Rotation();
        HandleInteraction();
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
    /// UI表示を拾ったときの処理
    /// </summary>
    void HandleInteraction()
    {
        //範囲内に対象がいて、持つことができるならUIを表示
        if(currentTarget != null && currentTarget.CanInteract(this))
        {
            interactionUI.SetActive(true);
            promptText.text = currentTarget.GetPromptText();

            if(Input.GetKeyDown(KeyCode.F))
            {
                currentTarget.Interact(this);
            }
        }
        else
        {
            interactionUI.SetActive(false);
        }
    }

    /// <summary>
    /// Stickから呼ばれる
    /// 棒を手にセットする
    /// </summary>
    public void HoldStick(Stick stick)
    {
        CurrentStick = stick;
        stick.transform.SetParent(itemSetPosition);
        stick.transform.localPosition = Vector3.zero;
    }

    private void OnTriggerEnter(Collider other)
    {
        //IInteractableを継承したコンポーネントがアタッチされていたら
        if (other.TryGetComponent(out IInteractable interactable))
        {
            currentTarget = interactable;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out IInteractable interactable) && interactable == currentTarget)
        {
            currentTarget = null;
        }
    }
}