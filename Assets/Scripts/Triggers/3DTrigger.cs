using StatePattern;
using UnityEngine;
using UnityEngine.Rendering;

public class ThreeDeeTrigger : MonoBehaviour
{
    [SerializeField] private GameObject awakenObject;
    void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Box"))
        {
            awakenObject.SetActive(true);
        }
    }
}
