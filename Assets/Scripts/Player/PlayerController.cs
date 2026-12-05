// using UnityEngine;
// using UnityEngine.InputSystem;

// [RequireComponent(typeof(CharacterController))]
// public class PlayerController : MonoBehaviour
// {
//     [Header("Movement")]
//     public float moveSpeed = 4f;
//     public float mouseSensitivity = 2f;
//     public float gravity = -20f;

//     [Header("Interaction")]
//     public float interactDistance = 2.5f;
//     public LayerMask interactMask; // сюда выбери слой Passenger в инспекторе

//     private CharacterController cc;
//     private Transform cam;
//     private float pitch = 0f;
//     private Vector3 velocity;

//     private void Awake()
//     {
//         cc = GetComponent<CharacterController>();
//         cam = GetComponentInChildren<Camera>().transform;

//         Cursor.lockState = CursorLockMode.Locked;
//         Cursor.visible = false;
//     }

//     private void Update()
//     {
//         // Если экран уже открыт — не обрабатываем ввод вообще
//         if (GameManager.Instance != null && GameManager.Instance.passengerScreen != null 
//             && GameManager.Instance.passengerScreen.gameObject.activeSelf)
//         {
//             return; 
//         }

//         HandleLook();
//         HandleMovement();
//         HandleInteract();
//     }

//     // --- Поворот камеры мышью ---
//     private void HandleLook()
//     {
//         var mouse = Mouse.current;
//         if (mouse == null) return;

//         Vector2 delta = mouse.delta.ReadValue() * mouseSensitivity * 0.1f;

//         // Горизонталь — крутим тело (капсулу)
//         transform.Rotate(Vector3.up * delta.x);

//         // Вертикаль — крутим только камеру (чтобы тело не наклонялось)
//         pitch -= delta.y;
//         pitch = Mathf.Clamp(pitch, -80f, 80f);
//         cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
//     }

//     // --- WASD ---
//     private void HandleMovement()
//     {
//         var kb = Keyboard.current;
//         if (kb == null) return;

//         Vector2 input = Vector2.zero;
//         if (kb.wKey.isPressed) input.y += 1;
//         if (kb.sKey.isPressed) input.y -= 1;
//         if (kb.aKey.isPressed) input.x -= 1;
//         if (kb.dKey.isPressed) input.x += 1;
//         input = input.normalized;

//         // Движение относительно направления взгляда (без учёта наклона камеры)
//         Vector3 move = (transform.right * input.x + transform.forward * input.y) * moveSpeed;

//         // Гравитация
//         if (cc.isGrounded && velocity.y < 0) velocity.y = -2f;
//         velocity.y += gravity * Time.deltaTime;

//         cc.Move((move + Vector3.up * velocity.y) * Time.deltaTime);
//     }

//     // --- E: рейкаст вперёд ---
//     private void HandleInteract()
//     {
//         var kb = Keyboard.current;
//         if (kb == null) return;

//         if (!kb.eKey.wasPressedThisFrame) return;

//         Debug.Log("Кнопка E нажата!"); // <--- ДОБАВЬ ЭТО

//         Ray ray = new Ray(cam.position, cam.forward);
//         if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactMask))
//         {
//             var passenger = hit.collider.GetComponentInParent<Passenger>();
//             if (passenger != null)
//             {
//                 GameManager.Instance.OpenPassenger(passenger);
//             }
//         }
//     }
// }




using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4f;
    public float mouseSensitivity = 2f;
    public float gravity = -20f;

    [Header("Interaction")]
    public float interactDistance = 2.5f;
    public LayerMask interactMask;

    private CharacterController cc;
    private Transform cam;
    private float pitch = 0f;
    private Vector3 velocity;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        cam = GetComponentInChildren<Camera>().transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.passengerScreen != null
            && GameManager.Instance.passengerScreen.gameObject.activeSelf)
        {
            return;
        }

        HandleLook();
        HandleMovement();
        HandleInteract();
    }

    private void HandleLook()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 delta = mouse.delta.ReadValue() * mouseSensitivity * 0.1f;
        transform.Rotate(Vector3.up * delta.x);

        pitch -= delta.y;
        pitch = Mathf.Clamp(pitch, -80f, 80f);
        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void HandleMovement()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        Vector2 input = Vector2.zero;
        if (kb.wKey.isPressed) input.y += 1;
        if (kb.sKey.isPressed) input.y -= 1;
        if (kb.aKey.isPressed) input.x -= 1;
        if (kb.dKey.isPressed) input.x += 1;
        input = input.normalized;

        Vector3 move = (transform.right * input.x + transform.forward * input.y) * moveSpeed;

        if (cc.isGrounded && velocity.y < 0) velocity.y = -2f;
        velocity.y += gravity * Time.deltaTime;

        cc.Move((move + Vector3.up * velocity.y) * Time.deltaTime);
    }

    private void HandleInteract()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        if (!kb.eKey.wasPressedThisFrame) return;

        Ray ray = new Ray(cam.position, cam.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactMask)) return;

        var door = hit.collider.GetComponentInParent<BusDoor>();
        if (door != null) { door.TryUse(); return; }

        var finish = hit.collider.GetComponentInParent<FinishButton>();
        if (finish != null) { finish.TryFinish(); return; }

        var passenger = hit.collider.GetComponentInParent<Passenger>();
        if (passenger != null) { GameManager.Instance.OpenPassenger(passenger); return; }
    }
}