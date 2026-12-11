using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Projétil disparado pela arma (Aula 09).
/// - Se colidir com um objeto de Tag "Alvo", avisa o alvo (que pisca, some e soma 1 ponto).
/// - Em qualquer outra colisão (muro, barreira, chão...), apenas desaparece, sem pontuar.
/// - Se não atingir nada, é removido após <see cref="lifetime"/> segundos.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class VRProjectileCollision : MonoBehaviour
{
    [SerializeField] private float lifetime = 6f;

    private static readonly List<VRProjectileCollision> ativos = new List<VRProjectileCollision>();
    private bool consumido;

    private void Awake()
    {
        Rigidbody corpo = GetComponent<Rigidbody>();
        corpo.useGravity = false;
        corpo.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    private void OnEnable() => ativos.Add(this);

    private void OnDisable() => ativos.Remove(this);

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (consumido)
            return;

        consumido = true;

        if (collision.collider.CompareTag("Alvo"))
        {
            AlvoTreino alvo = collision.collider.GetComponentInParent<AlvoTreino>();
            if (alvo != null)
                alvo.Atingir();
        }

        Destroy(gameObject);
    }

    /// <summary>Remove todos os projéteis em voo (usado ao reiniciar o treino).</summary>
    public static void RemoverTodos()
    {
        for (int i = ativos.Count - 1; i >= 0; i--)
        {
            if (ativos[i] != null)
                Destroy(ativos[i].gameObject);
        }
    }
}
