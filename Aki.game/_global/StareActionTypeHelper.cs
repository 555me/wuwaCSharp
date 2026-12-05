public static class StareActionTypeHelper
{
	public static string GetActionTypeName(EStareActionType type)
	{
		return type switch
		{
			EStareActionType.TurnToTargetForSmallAngle => "小角度转身看向目标", 
			EStareActionType.LookAtPlayer => "生态注视玩家", 
			EStareActionType.InterestEvent => "兴趣点注视", 
			EStareActionType.LevelEventEntityLookAt => "关卡行为-启用实体注视", 
			EStareActionType.TurnToPlayer => "转身面向玩家", 
			EStareActionType.SystemUI => "系统商店", 
			EStareActionType.Plot => "剧情", 
			EStareActionType.Photograph => "拍照系统", 
			_ => type.ToString(), 
		};
	}
}
