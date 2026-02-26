using UnityEngine;
using QFramework;
using UnityEngine.UI;
using TMPro;

public class BattlePanel : UIBase
{
    // --- UI 组件 ---
    private TMP_Text mTimeText;      // 显示倒计时
    private TMP_Text mGoldText;      // 显示本局金币
    private TMP_Text mDistanceText;  // 显示跑酷距离

    // --- 游戏逻辑数据 ---
    private float mRemainingTime = 60f; // 初始 1 分钟
    private int mCurrentGold = 0; 
    private bool mIsGameOver = false;

    public override void BindComponents()
    {
        // 按照你的路径查找组件
        mTimeText = transform.Find("TimeText")?.GetComponent<TMP_Text>();
        mGoldText = transform.Find("GoldText")?.GetComponent<TMP_Text>();
        mDistanceText = transform.Find("DistanceText")?.GetComponent<TMP_Text>();

        // 初始化显示
        UpdateUI();
    }

    //public override void OnOpen(object data = null)
    //{
    //    base.OnOpen(data);
    //    // 重置数据
    //    mRemainingTime = 60f;
    //    mCurrentGold = 0; 
    //    mIsGameOver = false;

    //    // 重置 Model 里的初始距离
    //    var model = this.GetModel<IPandaRunModel>();
    //    model.CurDistance.Value = 0;

    //    // 监听距离变化，自动更新 UI
    //    model.CurDistance.Register(dist =>
    //    {
    //        if (mDistanceText) mDistanceText.text = $"Dist: {dist:F1}m";
    //    }).UnRegisterWhenGameObjectDestroyed(gameObject);


    //    // 1. 监听金币增加事件
    //    this.RegisterEvent<GoldPickedEvent>(e =>
    //    {
    //        mCurrentGold += e.Amount;
    //        if (mGoldText != null) mGoldText.text = $"Gold: {mCurrentGold}";

    //        //Debug.Log($"面板收到金币更新: {mCurrentGold}");
    //    }).UnRegisterWhenGameObjectDestroyed(gameObject);

    //    // 2. 监听撞击事件
    //    this.RegisterEvent<ObstacleHitEvent>(e =>
    //    {
    //        Debug.Log("面板收到撞击消息，准备结算...");

    //        // 延迟一点点或者直接打开结算面板
    //        SimpleUIManager.Instance.OpenPanel("GameResultPanel", mCurrentGold);

    //        // 顺便把自己藏起来
    //        SimpleUIManager.Instance.HidePanel("BattlePanel");
    //    }).UnRegisterWhenGameObjectDestroyed(gameObject);


    //    Debug.Log(">>> 跑酷开始！ <<<");
    //}

    public override void OnOpen(object data = null)
    {
        base.OnOpen(data);
        var model = this.GetModel<IPandaRunModel>();

        // 监听时间
        model.RemainingTime.RegisterWithInitValue(t => {
            mTimeText.text = $"Time: {Mathf.CeilToInt(t)}s";
            if (t <= 0) this.SendCommand<GameOverCommand>(); // 时间到发指令
        }).UnRegisterWhenGameObjectDestroyed(gameObject);

        // 监听金币 (Panda 吃金币时直接改 Model 即可)
        model.CurGold.RegisterWithInitValue(g => {
            mGoldText.text = $"Gold: {g}";
        }).UnRegisterWhenGameObjectDestroyed(gameObject);

        // 监听距离
        model.CurDistance.RegisterWithInitValue(d => {
            mDistanceText.text = $"Dist: {d:F1}m";
        }).UnRegisterWhenGameObjectDestroyed(gameObject);

        // 监听撞击
        this.RegisterEvent<ObstacleHitEvent>(e => {
            this.SendCommand<GameOverCommand>();
        }).UnRegisterWhenGameObjectDestroyed(gameObject);


        // 一切就绪后，发送开始指令
        this.SendCommand<StartGameCommand>();
    }

    private void Update()
    {
        if (mIsGameOver) return;
         
        //// 这里不再手动算 mDistance += Time.deltaTime * 10f;
        //// 只需要处理倒计时逻辑
        //if (mRemainingTime > 0)
        //{
        //    mRemainingTime -= Time.deltaTime;
        //    if (mTimeText) mTimeText.text = $"Time: {Mathf.CeilToInt(mRemainingTime)}s";
        //}
        //else
        //{
        //    mRemainingTime = 0;
        //    OnTimeUp();
        //}


        var model = this.GetModel<IPandaRunModel>();

        // 只有在游戏中，且时间大于 0 时，扣除时间
        if (model.State.Value == GameState.Playing)
        {
            if (model.RemainingTime.Value > 0)
            {
                model.RemainingTime.Value -= Time.deltaTime;
            }
            else
            {
                // 时间到了，直接发结束指令
                this.SendCommand<GameOverCommand>();
            }
        }

    }

    private void UpdateUI()
    {
        if (mTimeText) mTimeText.text = $"Time: {Mathf.CeilToInt(mRemainingTime)}s";
        if (mGoldText) mGoldText.text = $"Gold: {mCurrentGold}";
        //if (mDistanceText) mDistanceText.text = $"Dist: {mDistance:F1}m";
    }

    /// <summary>
    /// 提供给外部（如 PandaController）调用的增加金币接口
    /// </summary>
    public void AddGold(int amount)
    {
        mCurrentGold += amount;
    }

    private void OnTimeUp()
    {
        mIsGameOver = true;
        Debug.Log(">>> 时间到！游戏结束 <<<");

        // 1. 停止游戏逻辑（比如停止角色移动、销毁障碍物生成器）
        // this.SendCommand<StopGameCommand>();

        // 2. 准备结算数据
        // 假设我们要存排名，可以将 mDistance 传给 Model 或 SaveSystem

        // 3. 打开结算界面，并将本局金币传过去
        SimpleUIManager.Instance.OpenPanel("GameResultPanel", mCurrentGold);

        // 也可以选择关闭自己
        // SimpleUIManager.Instance.HidePanel("BattlePanel");
    }
}