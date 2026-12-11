using System.Collections;
using UnityEngine;

/// <summary>
/// Alvo circular de treino. Fica no objeto "Disco" de cada alvo, junto com o Collider
/// e a Tag "Alvo". Os anéis coloridos são filhos do Disco.
/// Ao ser atingido: pisca, desaparece e soma 1 ponto no placar.
/// Também recebe as mensagens do CardboardReticlePointer (OnPointerEnter/Exit/Click)
/// para dar um leve destaque quando o retículo passa sobre ele.
/// </summary>
[DisallowMultipleComponent]
public class AlvoTreino : MonoBehaviour
{
    [SerializeField] private GerenciadorPartida gerenciador;

    [Header("Efeito ao ser atingido")]
    [SerializeField] private int piscadas = 4;
    [SerializeField] private float duracaoPiscar = 0.6f;
    [SerializeField] private Color corPiscar = new Color(1f, 0.92f, 0.35f, 1f);

    [Header("Destaque do retículo")]
    [SerializeField] private float escalaDestaque = 1.06f;

    private static readonly int EmissaoId = Shader.PropertyToID("_EmissionColor");

    private Renderer[] partes;
    private Collider[] colisores;
    private MaterialPropertyBlock bloco;
    private Vector3 escalaOriginal;
    private Coroutine rotina;
    private bool atingido;

    public bool Atingido => atingido;

    private void Awake()
    {
        partes = GetComponentsInChildren<Renderer>(true);
        colisores = GetComponentsInChildren<Collider>(true);
        bloco = new MaterialPropertyBlock();
        escalaOriginal = transform.localScale;
    }

    /// <summary>Chamado pelo projétil. Retorna falso se o alvo já tinha sido atingido.</summary>
    public bool Atingir()
    {
        if (atingido)
            return false;

        atingido = true;
        DefinirColisores(false);
        transform.localScale = escalaOriginal;

        GerenciadorPartida g = gerenciador != null ? gerenciador : GerenciadorPartida.Instancia;
        if (g != null)
            g.RegistrarAcerto(this);

        if (rotina != null)
            StopCoroutine(rotina);
        rotina = StartCoroutine(PiscarESumir());
        return true;
    }

    /// <summary>Volta o alvo ao estado inicial (usado ao reiniciar o treino).</summary>
    public void Restaurar()
    {
        if (rotina != null)
        {
            StopCoroutine(rotina);
            rotina = null;
        }

        atingido = false;
        transform.localScale = escalaOriginal;
        DefinirEmissao(Color.black);
        DefinirVisivel(true);
        DefinirColisores(true);
    }

    private IEnumerator PiscarESumir()
    {
        float meioCiclo = duracaoPiscar / Mathf.Max(1, piscadas * 2);
        DefinirEmissao(corPiscar);

        for (int i = 0; i < piscadas; i++)
        {
            DefinirVisivel(true);
            yield return new WaitForSeconds(meioCiclo);
            DefinirVisivel(false);
            yield return new WaitForSeconds(meioCiclo);
        }

        DefinirVisivel(false);
        DefinirEmissao(Color.black);
        rotina = null;
    }

    private void DefinirVisivel(bool visivel)
    {
        foreach (Renderer r in partes)
        {
            if (r != null)
                r.enabled = visivel;
        }
    }

    private void DefinirColisores(bool ativos)
    {
        foreach (Collider c in colisores)
        {
            if (c != null)
                c.enabled = ativos;
        }
    }

    private void DefinirEmissao(Color cor)
    {
        foreach (Renderer r in partes)
        {
            if (r == null)
                continue;
            r.GetPropertyBlock(bloco);
            bloco.SetColor(EmissaoId, cor);
            r.SetPropertyBlock(bloco);
        }
    }

    // ----- Mensagens enviadas pelo CardboardReticlePointer (Layer Interactive) -----

    public void OnPointerEnter()
    {
        if (!atingido)
            transform.localScale = escalaOriginal * escalaDestaque;
    }

    public void OnPointerExit()
    {
        transform.localScale = escalaOriginal;
    }

    public void OnPointerClick()
    {
        // O disparo é tratado pelo VRGazeInteractor; nada a fazer aqui.
    }
}
