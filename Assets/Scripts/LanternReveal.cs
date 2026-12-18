using UnityEngine;

[ExecuteAlways] // Permite ver el efecto en el editor sin darle a Play
public class LanternReveal : MonoBehaviour
{
    [Tooltip("El material que usa el Shader Graph de las letras")]
    public Material hiddenTextMaterial;

    [Tooltip("Opcional: Si tienes un componente Light, sincroniza el ángulo y rango")]
    public Light spotLight;

    void Update()
    {
        if (hiddenTextMaterial == null) return;

        // Enviamos posición y dirección hacia adelante (eje Z azul)
        hiddenTextMaterial.SetVector("lightPos", transform.position);
        hiddenTextMaterial.SetVector("lightDir", transform.forward);

        // Si asignaste una luz real de Unity, copiamos sus valores automáticamente
        if (spotLight != null && spotLight.type == LightType.Spot)
        {
            hiddenTextMaterial.SetFloat("lightAngle", spotLight.spotAngle);
            hiddenTextMaterial.SetFloat("lightRange", spotLight.range);
        }
    }
}
