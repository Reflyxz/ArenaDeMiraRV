using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Modo de teste no computador (Unity Editor), sem celular nem visor:
/// mover o mouse gira a visão; o botão esquerdo dispara (ver EntradaRV).
/// Gira o objeto Player (pai da câmera), para não conflitar com o
/// Tracked Pose Driver, que controla a câmera quando o Cardboard está ativo.
/// Quando o XR está ativo (celular), este script não faz nada.
/// </summary>
public class ControleMouseEditor : MonoBehaviour
{
    [Tooltip("Graus por pixel de movimento do mouse.")]
    [SerializeField] private float sensibilidade = 0.12f;
    [SerializeField] private float limiteVertical = 70f;
    [Tooltip("Prende o cursor na janela Game ao clicar (Esc libera).")]
    [SerializeField] private bool travarCursorAoClicar = true;

    private float yaw;
    private float pitch;

    private void Start()
    {
        Vector3 angulos = transform.localEulerAngles;
        yaw = angulos.y;
        pitch = Mathf.DeltaAngle(0f, angulos.x);
    }

    private void Update()
    {
        if (EntradaRV.XRAtivo || !Application.isFocused)
            return;

#if ENABLE_INPUT_SYSTEM
        Mouse mouse = Mouse.current;
        if (mouse == null)
            return;

        if (travarCursorAoClicar && mouse.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        Keyboard teclado = Keyboard.current;
        if (teclado != null && teclado.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        Vector2 delta = mouse.delta.ReadValue();
#else
        if (travarCursorAoClicar && Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        Vector2 delta = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 10f;
#endif

        yaw += delta.x * sensibilidade;
        pitch = Mathf.Clamp(pitch - delta.y * sensibilidade, -limiteVertical, limiteVertical);
        transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
