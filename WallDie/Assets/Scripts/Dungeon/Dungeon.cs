using System.Collections;
using UnityEngine;

public class Dungeon : MonoBehaviour
{
    public Transform pointStart;

    void Start()
    {
        StartCoroutine(StartDungeon());
    }

    IEnumerator StartDungeon()
    {
        //设定初始出生点的位置
        Player.instance.transform.position = pointStart.position;
        yield return new WaitForSeconds(2);
        Player.instance.canMove = true;
    }


}