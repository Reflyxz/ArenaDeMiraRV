using UnityEngine;

/// <summary>
/// Garante que um texto 3D (TextMesh) tenha fonte e material atribuídos,
/// usando a fonte embutida do Unity. Útil caso a referência da fonte se perca.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(TextMesh), typeof(MeshRenderer))]
public class TextoRV : MonoBehaviour
{
    private void OnEnable()
    {
        TextMesh texto = GetComponent<TextMesh>();
        if (texto.font == null)
        {
            Font fonte = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (fonte == null)
                return;
            texto.font = fonte;
        }

        MeshRenderer render = GetComponent<MeshRenderer>();
        if (render.sharedMaterial == null && texto.font.material != null)
            render.sharedMaterial = texto.font.material;
    }
}
