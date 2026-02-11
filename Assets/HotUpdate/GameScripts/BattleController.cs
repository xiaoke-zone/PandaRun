using UnityEngine;
using QFramework;
using System.Collections;

// 【热更层代码】
public class BattleController : MonoBehaviour, IController
{
    public IArchitecture GetArchitecture() => GameApp.Interface;

    private void Start()
    {
        // 注册监听：当选关面板发送 StartBattleEvent 时执行
        this.RegisterEvent<StartBattleEvent>(OnStartBattle);
    }

    private void OnStartBattle(StartBattleEvent e)
    { 

        // 1. 获取存档数据
        var saveSystem = GameApp.Interface.GetSystem<ISaveSystem>();
    }

   

    private void OnDestroy()
    {
        // 记得取消监听
        this.UnRegisterEvent<StartBattleEvent>(OnStartBattle);
    }
}