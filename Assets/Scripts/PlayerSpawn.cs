using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    void Start()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            player.transform.position = transform.position;
            player.transform.rotation = transform.rotation;
            Debug.Log("Player moved to spawn: " + transform.position);
        }
        else
        {
            Debug.LogError("Player not found!");
        }
    }
}