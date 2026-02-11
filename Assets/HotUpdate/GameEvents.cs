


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
