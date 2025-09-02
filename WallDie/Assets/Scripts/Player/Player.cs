using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player instance;
    public Camera mainCam;
    public bool canMove = false;

    // 添加刚体引用
    public Rigidbody2D rb;

    private Vector2 offsetMousePos;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            //点击鼠标左键时更新偏移量
            offsetMousePos = transform.position - mainCam.ScreenToWorldPoint(Input.mousePosition);
        }

        if (Input.GetMouseButton(0) && canMove)
        {
            //Debug.Log(offsetMousePos);
            // 获取鼠标位置并转换为世界坐标
            Vector2 targetPosition = (Vector2)mainCam.ScreenToWorldPoint(Input.mousePosition) + offsetMousePos;

            // 使用刚体移动而不是直接变换位置，以获得正确的物理碰撞检测
            // rb.MovePosition(Vector2.Lerp(transform.position, targetPosition, 0.6f));
            transform.position = Vector2.Lerp(transform.position, targetPosition, 0.6f);
        }

    }

    // 使用2D碰撞检测方法
    public void OnHandller(PolygonCollider2D a, Collider2D other)
    {
        //不能移动就不判断碰撞
        if (!canMove) return;

        if (other.CompareTag("Wall"))
        {
            Debug.Log("似了");
            DungeonLoad.instance.ResetDungeon();
            // StartCoroutine(Die());
        }
        else if (other.CompareTag("End"))
        {
            Debug.Log("过关了");
        }

        // 这里可以添加更多碰撞处理逻辑
        // 例如：游戏结束、生命值减少等
    }

    // IEnumerator Die()
    // {
    //     Debug.Log("死亡中");
    //     canMove = false;
    //     DungeonLoad.instance.ResetDungeon();
    //     yield return new WaitForSeconds(2);
    //     canMove = true;
    //     Debug.Log("死完了");
    // }

}