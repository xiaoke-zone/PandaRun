using UnityEngine;
using UnityEngine.UI;
using QFramework;
using TMPro;

// 继承你的 UIBase 以接入 SimpleUIManager 
public class GameResultPanel : UIBase
{
    // --- UI 组件 ---
    private TMP_Text mCurrentGoldText; // 本局获得
    private TMP_Text mTotalGoldText;   // 账户总计 
    private Button mBtnHome;       // 返回主页

    public override void BindComponents()
    {
        mCurrentGoldText = transform.Find("CurrentGoldText")?.GetComponent<TMP_Text>();
        mTotalGoldText = transform.Find("TotalGoldText")?.GetComponent<TMP_Text>(); 
        mBtnHome = transform.Find("BtnHome")?.GetComponent<Button>();

        // 绑定返回主页逻辑
        mBtnHome?.onClick.RemoveAllListeners();
        mBtnHome?.onClick.AddListener(() =>
        {
            var sceneSystem = GameApp.Interface.GetSystem<ISceneSystem>();
            sceneSystem.LoadScene("MainScene");
        });

        
    }

    /// <summary>
    /// 外部调用 OpenPanel("GameResultPanel", goldAmount) 时触发
    /// </summary>
    public override void OnOpen(object data = null)
    {
        base.OnOpen(data);

        int goldCollectedThisRound = 0;
        if (data is int amount)
        {
            goldCollectedThisRound = amount;
        }

        // 执行核心保存逻辑
        ProcessGameOver(goldCollectedThisRound);
    }

    private void ProcessGameOver(int goldCollectedThisRound)
    {
        var model = this.GetModel<IPandaRunModel>();
        var saveSystem = this.GetSystem<ISaveSystem>();

        // 1. 更新内存数据 (Model)
        model.TotalGold.Value += goldCollectedThisRound;

        // 2. 同步并持久化 (System)
        // 确保 SaveData 不为空（在 SaveSystem.Load 里处理更好，这里做二次保险）
        if (saveSystem.SaveData != null)
        {
            saveSystem.SaveData.TotalGold = model.TotalGold.Value;
            saveSystem.Save();
        }

        // 3. UI 表现
        if (mCurrentGoldText != null)
            mCurrentGoldText.text = $"本局游戏获得金币: {goldCollectedThisRound}";

        if (mTotalGoldText != null)
            mTotalGoldText.text = $"Total: {model.TotalGold.Value}";

        Debug.Log($"[PandaRun] 结算完成。本局: {goldCollectedThisRound}, 总计: {model.TotalGold.Value}");
    }
}
