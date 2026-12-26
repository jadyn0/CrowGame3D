using StatePattern;
using UnityEngine;

public class SlidingDeath : MonoBehaviour
{
    [SerializeField] private float speed;
    private bool stop;

    private CrowController crowController;



    private void Start()
    {
        transform.gameObject.SetActive(false);
    }
    void Update()
    {
        if (!stop)
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }
        
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            crowController = col.GetComponent<CrowController>();
            crowController.DieStateEnter();
        }
        if (col.CompareTag("Stopper"))
        {
            stop = true;
        }
    }
}
