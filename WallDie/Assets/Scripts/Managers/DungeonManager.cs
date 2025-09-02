using UnityEngine;

public class DungeonManager : MonoBehaviour
{
    public static DungeonManager instance;
    public int curDungeonId;


    void Awake()
    {
        instance ??= this;
    }

    void InitDungeon()
    {

    }
}