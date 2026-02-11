using UnityEngine;
using UnityEngine.UI;
using QFramework;
using TMPro;

public class ItemSelectPanel : UIBase
{
    // --- UI 组件 ---
    private Button mBtnBack;
    private Button mBtnGameStart;
    private TMP_Text mGoldText;

    
    // --- 内部状态 ---
    private int mCurrentGold = 0;

    public override void BindComponents()
    {
        // 1. 按照你的路径查找规则绑定组件
        mBtnBack = transform.Find("BtnBack")?.GetComponent<Button>();
        mBtnGameStart = transform.Find("BtnGameStart")?.GetComponent<Button>();
        mGoldText = transform.Find("GoldText")?.GetComponent<TMP_Text>();

       

        // 2. 绑定事件
        mBtnBack?.onClick.RemoveAllListeners();
        mBtnBack?.onClick.AddListener(() =>
        {
            // 返回主界面
            SimpleUIManager.Instance.OpenPanel("MainUIPanel");
        });

        mBtnGameStart?.onClick.RemoveAllListeners();
        mBtnGameStart?.onClick.AddListener(() =>
        {
            var sceneSystem = GameApp.Interface.GetSystem<ISceneSystem>();
            sceneSystem.LoadScene("GameScene");
        });

        // 【关键】利用 QFramework 的数据绑定
        // 只要 TotalGold 发生变化，UI 会自动更新
        this.GetModel<IPandaRunModel>().TotalGold.RegisterWithInitValue(newGold =>
        {
            if (mGoldText != null) mGoldText.text = $"Coins: {newGold}";
        }).UnRegisterWhenGameObjectDestroyed(gameObject);

    }

    /// <summary>
    /// 当 SimpleUIManager 执行 OpenPanel 时会被触发
    /// </summary>
    /// <param name="data">可以是金币数量、玩家等级等自定义对象</param>
    public override void OnOpen(object data = null)
    {
        base.OnOpen(data);

        // 如果传了金币数据进来，更新 UI
        if (data is int goldCount)
        {
            mCurrentGold = goldCount;
            if (mGoldText != null) mGoldText.text = $"Coins: {mCurrentGold}";
        }

        Debug.Log("道具选择界面已打开");
    }
}