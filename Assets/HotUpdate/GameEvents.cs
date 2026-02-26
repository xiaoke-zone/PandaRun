


//  struct   改成   class

public class SunChangedEvent
{ 
}
 
public class OnCardSelectedEvent
{ 
}


public class OnShovelSelectedEvent { }

// 【热更层代码】
public class StartBattleEvent
{ 
}


// 捡到金币事件
public class GoldPickedEvent
{
    public int Amount; // 默认传 1，如果有大金币可以传更多
}

// 碰到障碍物事件
public class ObstacleHitEvent { }


/// <summary>
/// 游戏结束事件
/// </summary>
public class GameOverEvent
{
    // 如果需要传递额外信息可以在这里加，比如结束原因
}
