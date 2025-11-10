using System;
using UnityEngine;

public class CrookDetector : MonoBehaviour
{
    public event Action CrookDetected;
    public event Action CrookMissed;

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.TryGetComponent<Crook>(out _))
            CrookDetected?.Invoke();
    }

    private void OnTriggerExit(Collider collider)
    {
        if (collider.gameObject.TryGetComponent<Crook>(out _))
            CrookMissed?.Invoke();
    }
}