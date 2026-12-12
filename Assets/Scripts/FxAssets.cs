using UnityEngine;

/// <summary>
/// Références d'assets pour les effets (assignées par Etape2SceneBuilder dans la scène,
/// donc valides en play mode ET dans les builds).
/// </summary>
public class FxAssets : MonoBehaviour
{
    public static FxAssets Instance { get; private set; }

    [Tooltip("Texture douce (cercle dégradé) utilisée pour les particules")]
    public Texture2D softTexture;

    void Awake()
    {
        Instance = this;
    }
}
