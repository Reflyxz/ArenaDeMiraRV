using UnityEngine;

/// <summary>
/// Disparo por olhar (para óculos/visores sem botão): mantenha o retículo sobre um
/// alvo por <see cref="tempoParaDisparar"/> segundos e a arma dispara sozinha.
/// Um anel de pontos em volta do retículo mostra o carregamento.
/// Fica na Main Camera. Desmarque "ativo" para desligar.
/// </summary>
[RequireComponent(typeof(Camera))]
public class DisparoPorOlhar : MonoBehaviour
{
    [SerializeField] private bool ativo = true;
    [Tooltip("Segundos olhando para o alvo até disparar.")]
    [SerializeField] private float tempoParaDisparar = 1.2f;
    [Tooltip("Espera extra depois de cada disparo automático.")]
    [SerializeField] private float pausaAposDisparo = 0.6f;
    [SerializeField] private float maxDistance = 60f;
    [SerializeField] private VRGazeInteractor interactor;
    [Tooltip("Pontos do anel indicador, em ordem (acendem conforme o tempo passa).")]
    [SerializeField] private Renderer[] pontosIndicador;

    private AlvoTreino alvoAtual;
    private float tempo;

    private void Awake()
    {
        if (interactor == null)
            interactor = GetComponent<VRGazeInteractor>();
    }

    private void Update()
    {
        float progresso = 0f;
        GerenciadorPartida partida = GerenciadorPartida.Instancia;
        bool podeDisparar = ativo && interactor != null && (partida == null || !partida.PartidaConcluida);

        AlvoTreino alvo = podeDisparar ? AlvoMirado() : null;
        if (alvo != alvoAtual)
        {
            alvoAtual = alvo;
            tempo = 0f;
        }

        if (alvo != null)
        {
            tempo += Time.deltaTime;
            progresso = Mathf.Clamp01(tempo / tempoParaDisparar);
            if (tempo >= tempoParaDisparar)
            {
                interactor.Disparar();
                tempo = -pausaAposDisparo;
                progresso = 0f;
            }
        }

        AtualizarIndicador(progresso);
    }

    private AlvoTreino AlvoMirado()
    {
        Transform cam = transform;
        if (!Physics.Raycast(new Ray(cam.position, cam.forward), out RaycastHit hit, maxDistance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return null;

        if (!hit.collider.CompareTag("Alvo"))
            return null;

        AlvoTreino alvo = hit.collider.GetComponentInParent<AlvoTreino>();
        return alvo != null && !alvo.Atingido ? alvo : null;
    }

    private void AtualizarIndicador(float progresso)
    {
        if (pontosIndicador == null)
            return;

        int acesos = Mathf.FloorToInt(progresso * pontosIndicador.Length);
        for (int i = 0; i < pontosIndicador.Length; i++)
        {
            if (pontosIndicador[i] != null)
                pontosIndicador[i].enabled = i < acesos;
        }
    }

    private void OnDisable()
    {
        AtualizarIndicador(0f);
    }
}
