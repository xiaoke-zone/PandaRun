using UnityEngine;
using QFramework;

public class CameraFollow : MonoBehaviour
{
    // 需要跟随的目标
    public Transform Target;

    // 摄像机相对于目标的偏移量
    private Vector3 mOffset;

    // 平滑跟随的速度（数值越大越紧跟，越小越平滑）
    public float SmoothSpeed = 10f;

    // 是否已经初始化
    private bool mIsInitialized = false;

    /// <summary>
    /// 初始化跟随逻辑
    /// </summary>
    public void Init(Transform target)
    {
        Target = target;
        // 计算初始偏移：比如摄像机在熊猫后方 5 米，上方 3 米
        // 建议在编辑器里调好摄像机位置后再启动，脚本会自动记录这个相对位置
        mOffset = transform.position - Target.position;
        mIsInitialized = true;
    }

    // 使用 LateUpdate 确保在熊猫移动之后再更新摄像机位置，防止画面抖动
    void LateUpdate()
    {
        if (!mIsInitialized || Target == null) return;

        // 1. 计算目标位置（熊猫当前位置 + 初始偏移）
        Vector3 targetPosition = Target.position + mOffset;

        // 2. 跑酷游戏的特殊处理：
        // 如果你不希望摄像机随着熊猫左右横移（-2, 0, 2）而剧烈晃动，
        // 可以锁定摄像机的 X 轴为 0
        targetPosition.x = 0;

        // 3. 平滑插值
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * SmoothSpeed);
    }
}