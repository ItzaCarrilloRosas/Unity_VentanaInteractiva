using UnityEngine;

public class AbrirEnlace : MonoBehaviour
{
    public void Abrir(string url)
    {
        Application.OpenURL(url);
    }
}
