using UnityEngine;

public class Dungeon : MonoBehaviour
{
    public Transform pointStart;

    void Start()
    {
        StartDungeon();
    }

    void StartDungeon()
    {
        //设定初始出生点的位置
        Player.instance.transform.position = pointStart.position;
    }


}