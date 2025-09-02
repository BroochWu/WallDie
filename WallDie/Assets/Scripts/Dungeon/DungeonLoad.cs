using UnityEngine;

public class DungeonLoad : MonoBehaviour
{
    public static DungeonLoad instance;
    public Transform dungeonContainer;

    void Awake()
    {
        instance ??= this;
    }

    void Start()
    {
        InitDungeon();
    }

    void InitDungeon()
    {
        foreach (Transform child in dungeonContainer)
        {
            Destroy(child.gameObject);
        }
        var id = DungeonManager.instance.curDungeonId;
        Instantiate(Resources.Load($"Prefabs/Dungeons/dungeon_{id}"), dungeonContainer);
    }

    public void ResetDungeon()
    {
        Player.instance.canMove = false;
        InitDungeon();
    }

}