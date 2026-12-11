using UnityEngine;

/// <summary>
/// Controla a partida: placar "Alvos: X/5", mensagem de conclusão e reinício.
/// </summary>
public class GerenciadorPartida : MonoBehaviour
{
    [Header("Alvos da arena")]
    [SerializeField] private AlvoTreino[] alvos;

    [Header("Textos 3D (filhos da Main Camera)")]
    [SerializeField] private TextMesh textoPlacar;
    [SerializeField] private GameObject painelConclusao;
    [SerializeField] private TextMesh textoConclusao;

    [Header("Reinício")]
    [Tooltip("Tempo mínimo após a conclusão antes que um novo acionamento reinicie.")]
    [SerializeField] private float esperaParaReiniciar = 0.8f;
    [Tooltip("Reinicia sozinho após estes segundos (0 = desativado). Útil em óculos sem botão.")]
    [SerializeField] private float reinicioAutomatico = 6f;
    [SerializeField] private TextMesh textoReiniciar;

    private int acertos;
    private bool concluida;
    private float liberarReinicioEm;
    private float concluidaEm;
    private int ultimoSegundoMostrado = -1;

    public static GerenciadorPartida Instancia { get; private set; }

    public bool PartidaConcluida => concluida;
    public int Acertos => acertos;
    public int Total => alvos != null ? alvos.Length : 0;

    private void Awake()
    {
        Instancia = this;
    }

    private void OnDestroy()
    {
        if (Instancia == this)
            Instancia = null;
    }

    private void Start()
    {
        Reiniciar();
    }

    private void Update()
    {
        if (!concluida || reinicioAutomatico <= 0f)
            return;

        float restante = concluidaEm + reinicioAutomatico - Time.time;
        if (restante <= 0f)
        {
            Reiniciar();
            return;
        }

        int segundos = Mathf.CeilToInt(restante);
        if (textoReiniciar != null && segundos != ultimoSegundoMostrado)
        {
            ultimoSegundoMostrado = segundos;
            textoReiniciar.text = $"Reiniciando em {segundos} s (ou toque/clique)";
        }
    }

    public void RegistrarAcerto(AlvoTreino alvo)
    {
        if (concluida)
            return;

        acertos = Mathf.Min(acertos + 1, Total);
        AtualizarPlacar();

        if (acertos >= Total)
            Concluir();
    }

    /// <summary>Chamado pelo próximo acionamento depois da conclusão.</summary>
    public void TentarReiniciar()
    {
        if (concluida && Time.time >= liberarReinicioEm)
            Reiniciar();
    }

    public void Reiniciar()
    {
        VRProjectileCollision.RemoverTodos();

        if (alvos != null)
        {
            foreach (AlvoTreino alvo in alvos)
            {
                if (alvo != null)
                    alvo.Restaurar();
            }
        }

        acertos = 0;
        concluida = false;

        if (painelConclusao != null)
            painelConclusao.SetActive(false);

        AtualizarPlacar();
    }

    private void Concluir()
    {
        concluida = true;
        concluidaEm = Time.time;
        ultimoSegundoMostrado = -1;
        liberarReinicioEm = Time.time + esperaParaReiniciar;

        if (textoConclusao != null)
            textoConclusao.text = $"Treino concluído!\n{acertos} de {Total} alvos atingidos";

        if (painelConclusao != null)
            painelConclusao.SetActive(true);

        Debug.Log($"Treino concluído! {acertos} de {Total} alvos atingidos");
    }

    private void AtualizarPlacar()
    {
        if (textoPlacar != null)
            textoPlacar.text = $"Alvos: {acertos}/{Total}";
    }
}
