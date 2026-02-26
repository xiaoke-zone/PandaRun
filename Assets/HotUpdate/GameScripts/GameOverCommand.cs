using QFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class GameOverCommand : AbstractCommand
{
    protected override void OnExecute()
    {
        var model = this.GetModel<IPandaRunModel>();
        if (model.State.Value == GameState.GameOver) return; // 防止重复触发

        // 1. 修改状态
        model.State.Value = GameState.GameOver;

        // 2. 发送全局事件，通知 Panda 停止，生成器停止
        this.SendEvent<GameOverEvent>();

        // 3. 打开 UI
        SimpleUIManager.Instance.OpenPanel("GameResultPanel", model.CurGold.Value);
        SimpleUIManager.Instance.HidePanel("BattlePanel");

        Debug.Log(">>> Command: 游戏结束逻辑执行完毕 <<<");
    }
}
