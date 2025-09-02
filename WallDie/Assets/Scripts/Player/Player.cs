using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player instance;
    public Camera mainCam;
    public bool canMove = false;
    public Rigidbody2D rb;

    // 移动比例因子：屏幕移动1个单位，角色移动多少单位
    public float moveScaleFactor = 10f;

    private Vector3 initialClickPosition;
    private Vector3 initialPlayerPosition;
    private bool isDragging = false;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && canMove)
        {
            // 记录初始点击位置和玩家位置
            initialClickPosition = Input.mousePosition;
            initialPlayerPosition = transform.position;
            isDragging = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (isDragging && canMove)
        {
            // 计算屏幕上的移动距离（像素）
            Vector3 currentMousePosition = Input.mousePosition;
            Vector3 screenDelta = currentMousePosition - initialClickPosition;

            // 将屏幕移动距离转换为世界单位
            // 注意：这里使用正交相机的大小来计算屏幕到世界的转换比例
            float screenToWorldRatio = 2f * mainCam.orthographicSize / Screen.height;
            Vector3 worldDelta = screenDelta * screenToWorldRatio * moveScaleFactor;

            // 应用移动
            transform.position = initialPlayerPosition + worldDelta;
        }
    }

    void LateUpdate()
    {
        if (mainCam != null)
        {
            // 摄像机跟随玩家，但保持原有的Z坐标
            mainCam.transform.position = new Vector3(
                transform.position.x,
                transform.position.y,
                mainCam.transform.position.z
            );
        }
    }

    // 使用2D碰撞检测方法
    public void OnHandller(PolygonCollider2D a, Collider2D other)
    {
        if (!canMove) return;

        if (other.CompareTag("Wall"))
        {
            Debug.Log("似了");
            DungeonLoad.instance.ResetDungeon();
        }
        else if (other.CompareTag("End"))
        {
            Debug.Log("过关了");
            DungeonLoad.instance.Win();
        }
    }
}