using UnityEngine;

[CreateAssetMenu(fileName = "Room", menuName = "My Game/Rooms")] 
public class RoomManagement : ScriptableObject
{
    [Header("Informations")]
    public string roomCode;
    public string roomName;
    public int capacity;

    [Header("Position dans le bâtiment")]
    public Vector3 position;

    [Header("Dimensions")]
    public Vector3 size;
}
