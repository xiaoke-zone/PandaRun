using UnityEngine;
using QFramework;

 
public class PandaController : MonoBehaviour, IController, ICanSendEvent
{
    // --- 移动参数 ---
    public float ForwardSpeed = 8f;    // 自动前进速度
    public float LaneChangeSpeed = 10f; // 切换轨道时的横移速度

    // --- 轨道数据 ---
    private int mCurrentLane = 1;      // 当前轨道索引：0(-2), 1(0), 2(2)
    private float[] mLanes = { -2f, 0f, 2f };
    private Vector3 mTargetPosition;    // 目标位置

    // 实现 IBelongToArchitecture 接口（IController 内部要求）
    public IArchitecture GetArchitecture() => GameApp.Interface;

    void Start()
    {
        // 初始位置
        mTargetPosition = transform.position;
    }

    void Update()
    {
        // 只有在游戏中才允许移动和处理输入
        if (this.GetModel<IPandaRunModel>().State.Value != GameState.Playing) return;

        HandleInput();
        MovePanda();
    }

    /// <summary>
    /// 处理输入逻辑
    /// </summary>
    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            ChangeLane(-1);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            ChangeLane(1);
        }
    }

    /// <summary>
    /// 切换轨道计算
    /// </summary>
    private void ChangeLane(int direction)
    {
        mCurrentLane = Mathf.Clamp(mCurrentLane + direction, 0, 2);
    }

    /// <summary>
    /// 物理位移执行
    /// </summary>
    private void MovePanda()
    {
        float targetX = mLanes[mCurrentLane];
        float targetZ = transform.position.z + ForwardSpeed * Time.deltaTime;

        mTargetPosition = new Vector3(targetX, transform.position.y, targetZ);

        // 使用 Lerp 让横移更丝滑
        float newX = Mathf.Lerp(transform.position.x, mTargetPosition.x, Time.deltaTime * LaneChangeSpeed);

        transform.position = new Vector3(newX, transform.position.y, targetZ);


        // --- 核心同步逻辑 ---
        // 直接更新 Model 里的距离，由于 Panda 从 0 启动，Z 坐标就是距离
        this.GetModel<IPandaRunModel>().CurDistance.Value = transform.position.z;
    }
     

    /// <summary>
    /// 碰撞检测
    /// </summary>
    //public void OnTriggerEnter(Collider other)
    //{
    //    if (other.CompareTag("Coin"))
    //    {
    //        // 现在显式实现了 ICanSendEvent，这里不会再报错
    //        this.SendEvent(new GoldPickedEvent { Amount = 1 });

    //        Destroy(other.gameObject);
    //    }
    //    else if (other.CompareTag("Obstacle"))
    //    {
    //        Debug.Log("Panda 撞到了障碍物！");

    //        // 发送撞击事件
    //        this.SendEvent<ObstacleHitEvent>();

    //        // 禁用脚本，停止逻辑更新
    //        this.enabled = false;
    //    }
    //}


    /// <summary>
    /// 碰撞检测
    /// </summary>
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            // 1. 逻辑：发送金币增加事件
            //this.SendEvent(new GoldPickedEvent { Amount = 1 });

            // 直接修改 Model，UI 会自动因为 Register 而刷新
            this.GetModel<IPandaRunModel>().CurGold.Value += 1;
             

            // 2. 表现：播放音效（可选）
            // AudioKit.PlaySound("CoinSfx");

            // 3. 【重点修改】：严禁使用 Destroy！
            // 改为使用对象池回收，这样对象会被 SetActive(false) 并回到池子待命
            PoolManager.Instance.Recycle(other.gameObject);
        }
        else if (other.CompareTag("Obstacle"))
        {
            Debug.Log("Panda 撞到了障碍物！");

            // 发送撞击事件
            this.SendEvent<ObstacleHitEvent>();

            // 停止熊猫控制脚本
            this.enabled = false;
        }
    }
}