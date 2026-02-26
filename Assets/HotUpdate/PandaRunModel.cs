using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using QFramework;

public enum GameState
{
    NotStart,
    Playing,
    Paused,
    GameOver
}


public interface IPandaRunModel : IModel
{
    BindableProperty<int> TotalGold { get; }
    // 增加：当前跑酷距离（实时的）
    BindableProperty<float> CurDistance { get; }

    BindableProperty<GameState> State { get; }
    BindableProperty<int> CurGold { get; } 
    BindableProperty<float> RemainingTime { get; }
}

public class PandaRunModel : AbstractModel, IPandaRunModel
{
    public BindableProperty<int> TotalGold { get; } = new BindableProperty<int>();

    public BindableProperty<GameState> State { get; } = new BindableProperty<GameState>(GameState.NotStart);
    public BindableProperty<int> CurGold { get; } = new BindableProperty<int>(0);
    public BindableProperty<float> CurDistance { get; } = new BindableProperty<float>(0);
    public BindableProperty<float> RemainingTime { get; } = new BindableProperty<float>(60f);
     

    protected override void OnInit()
    {
        // 初始金币从 SaveSystem 加载
        var saveSystem = GameApp.Interface.GetSystem<ISaveSystem>();

        // 如果存档不存在，SaveData 可能为空，需要处理
        if (saveSystem.SaveData != null)
        {
            TotalGold.Value = saveSystem.SaveData.TotalGold;
        }
        else
        {
            TotalGold.Value = 0;
        }
    }
}
