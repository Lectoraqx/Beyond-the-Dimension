using UnityEngine;

public class AutoDestroyFX : MonoBehaviour
{
    public float lifetime = 0.2f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
