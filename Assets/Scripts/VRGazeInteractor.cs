using UnityEngine;

/// <summary>
/// Mira pelo olhar e disparo de projéteis (lógica da Aula 09).
/// Fica na Main Camera. O retículo central (CardboardReticlePointer) indica a mira;
/// a cada acionamento um projétil sai do PontoDisparo, na ponta da arma, em direção
/// ao ponto encontrado por um Raycast lançado do centro da câmera.
/// </summary>
[RequireComponent(typeof(Camera))]
public class VRGazeInteractor : MonoBehaviour
{
    [Header("Mira pelo olhar")]
    [Tooltip("Distância máxima do Raycast que encontra o ponto mirado.")]
    [SerializeField] private float maxDistance = 60f;
    [Tooltip("Camadas consideradas pelo Raycast de mira (Ignore Raycast fica de fora).")]
    [SerializeField] private LayerMask aimLayers = Physics.DefaultRaycastLayers;

    [Header("Disparo")]
    [Tooltip("Objeto vazio na ponta da arma (PontoDisparo).")]
    [SerializeField] private Transform shootPoint;
    [Tooltip("Prefab do projétil (Rigidbody sem gravidade).")]
    [SerializeField] private Rigidbody projectilePrefab;
    [SerializeField] private float launchSpeed = 20f;
    [SerializeField] private float secondsBetweenShots = 0.25f;
    [Tooltip("Animação de recuo da arma (opcional).")]
    [SerializeField] private RecuoArma recuo;

    [Header("Partida")]
    [SerializeField] private GerenciadorPartida gerenciador;

    private Camera vrCamera;
    private float nextShotTime;

    private void Awake()
    {
        vrCamera = GetComponent<Camera>();
        if (gerenciador == null)
            gerenciador = GerenciadorPartida.Instancia;
    }

    private void Update()
    {
        if (!EntradaRV.AcionouNesteQuadro)
            return;

        if (gerenciador == null)
            gerenciador = GerenciadorPartida.Instancia;

        // Depois do último alvo, o próximo acionamento reinicia o treino.
        if (gerenciador != null && gerenciador.PartidaConcluida)
        {
            gerenciador.TentarReiniciar();
            return;
        }

        Disparar();
    }

    /// <summary>Dispara um projétil (usado pelo acionamento e pelo DisparoPorOlhar).</summary>
    public bool Disparar()
    {
        if (projectilePrefab == null || shootPoint == null || Time.time < nextShotTime)
            return false;

        Transform cam = vrCamera.transform;
        Ray aimRay = new Ray(cam.position, cam.forward);

        // Ponto mirado: primeiro Collider sólido no centro da visão.
        Vector3 aimPoint = aimRay.GetPoint(maxDistance);
        if (Physics.Raycast(aimRay, out RaycastHit aimHit, maxDistance, aimLayers,
                QueryTriggerInteraction.Ignore))
            aimPoint = aimHit.point;

        // Direção da ponta da arma até o ponto mirado: o tiro converge para o retículo,
        // mesmo com a arma deslocada para a direita da tela.
        Vector3 direction = (aimPoint - shootPoint.position).normalized;
        if (Vector3.Dot(direction, cam.forward) <= 0f)
            direction = cam.forward;

        Rigidbody shot = Instantiate(projectilePrefab, shootPoint.position,
            Quaternion.LookRotation(direction));
        shot.useGravity = false;
        shot.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        shot.AddForce(direction * launchSpeed, ForceMode.VelocityChange);

        nextShotTime = Time.time + secondsBetweenShots;

        if (recuo != null)
            recuo.Disparar();
        return true;
    }
}
