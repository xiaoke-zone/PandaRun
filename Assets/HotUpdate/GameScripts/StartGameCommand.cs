using UnityEngine;
using QFramework;

public class StartGameCommand : AbstractCommand
{
    protected override void OnExecute()
    {
        var model = this.GetModel<IPandaRunModel>();

        // 1. 重置所有基础数据
        model.State.Value = GameState.Playing;
        model.CurGold.Value = 0;
        model.CurDistance.Value = 0;
        model.RemainingTime.Value = 60f; // 重新给 60 秒

        // 2. 如果场景里已经有熊猫，把它拉回到原点 (0,0,0) 并激活脚本
        var panda = GameObject.FindWithTag("Player");
        if (panda != null)
        {
            panda.transform.position = Vector3.zero;
            var controller = panda.GetComponent<PandaController>();
            if (controller != null) controller.enabled = true;
        }

        // 3. 正式切换状态为“正在进行中”
        // 这一步非常关键，因为 UI 和 Panda 都在 Update 里判断这个状态
        model.State.Value = GameState.Playing;

        Debug.Log("<color=lime>>>> StartGameCommand: 游戏正式开始！ <<<</color>");
    }
}