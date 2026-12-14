
using UnityEngine;

public class RoomPlacement : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private GameObject roomPrefab;

    [Header("Liste des salles")]
    [SerializeField] private RoomManagement[] rooms;

    private void Start()
    {
        PlaceRooms();
    }

    public void PlaceRooms()
    {
        if (roomPrefab == null)
        {
            Debug.LogError("Aucun prefab de salle assigné !");
            return;
        }

        if (rooms == null || rooms.Length == 0)
        {
            Debug.LogWarning("Aucune salle configurée !");
            return;
        }

        foreach (RoomManagement room in rooms)
        {
            if (room == null)
                continue;

            GameObject instance = Instantiate(
                roomPrefab,
                transform
            );

            instance.transform.localPosition = room.position;
            instance.transform.localScale = room.size;

            instance.name = room.roomCode;

            Debug.Log("Salle placée : " + room.roomName);
        }
    }
}
