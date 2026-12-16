using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
public class TriggerScript : MonoBehaviour
{
    [SerializeField] private string targetTag;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag(targetTag))
        {
            Debug.Log("GameObject1 collided with " + col.name);
        }
    }
}
