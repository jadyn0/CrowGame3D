using StatePattern;
using System;
using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    //[SerializeField] private GameObject[] objectsArray;
    //[SerializeField] private GameObject[] respawnPointArray;

    [SerializeField] private GameObject respawnPrefab;
    [SerializeField] private GameObject respawnPrefabLocation;

    [SerializeField] private CrowController crowController;
    public GameObject playerRespawnPoint;

    private GameObject prefab;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            
            Respawn();
        }
    }

    public void Respawn()
    {
        //for (int i = 0; i < objectsArray.Length; i++)
        //{
        //    objectsArray[i].transform.position = respawnPointArray[i].transform.position;
        //}

        crowController.checkpoint = transform.gameObject;
        if (prefab != null)
        {
            Destroy(prefab);
        }
        if (respawnPrefab!= null)
        {
            prefab = Instantiate(respawnPrefab, respawnPrefabLocation.transform.position, Quaternion.identity);
        }
        
    }
}
