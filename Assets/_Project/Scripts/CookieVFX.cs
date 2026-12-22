using UnityEngine;

public class CookieVFX : MonoBehaviour
{
    void OnEnable()
    {
        ParticleSystem VFX = gameObject.GetComponent<ParticleSystem>();
        float totalDuration = VFX.main.duration + VFX.main.startLifetime.constant;
        Destroy(gameObject, totalDuration);
    }
}