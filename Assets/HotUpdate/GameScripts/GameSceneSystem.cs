using QFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class GameSceneSystem : AbstractSystem
{
    protected override void OnInit() { }

    public void Update() // 在你的入口或者某个 Runner 的 Update 里调用
    {
        var model = this.GetModel<IPandaRunModel>();
        if (model.State.Value == GameState.Playing)
        {
            model.RemainingTime.Value -= Time.deltaTime;
        }
    }
}
