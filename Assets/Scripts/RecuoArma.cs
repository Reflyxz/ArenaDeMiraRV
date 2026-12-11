using UnityEngine;

/// <summary>
/// Pequena animação de recuo do braço com a arma a cada disparo.
/// Fica no objeto BracoArma (filho da Main Camera).
/// </summary>
public class RecuoArma : MonoBehaviour
{
    [SerializeField] private Vector3 deslocamento = new Vector3(0f, 0.006f, -0.035f);
    [SerializeField] private float anguloRecuo = 7f;
    [SerializeField] private float velocidadeRetorno = 9f;

    private Vector3 posicaoBase;
    private Quaternion rotacaoBase;
    private float intensidade;

    private void Awake()
    {
        posicaoBase = transform.localPosition;
        rotacaoBase = transform.localRotation;
    }

    public void Disparar()
    {
        intensidade = 1f;
    }

    private void LateUpdate()
    {
        if (intensidade <= 0f)
            return;

        intensidade = Mathf.MoveTowards(intensidade, 0f, Time.deltaTime * velocidadeRetorno);
        float k = intensidade * intensidade;
        transform.localPosition = posicaoBase + deslocamento * k;
        transform.localRotation = rotacaoBase * Quaternion.Euler(-anguloRecuo * k, 0f, 0f);
    }
}
