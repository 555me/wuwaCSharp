using System;
using Aki.Game.LevelGamePlay.PathEffect.Logic;

namespace Aki.Game.LevelGamePlay.PathEffect;

public static class PathEffectLogicFactory
{
	public static IPathEffectLogic? CreateLogic(EPathEffectLogicType logicType)
	{
		if (logicType == EPathEffectLogicType.FollowMovement)
		{
			return new FollowMovementPathEffectLogic();
		}
		Log.Instance.Error((ELogModule)346, (ELogAuthor)73, "[PathEffectLogicFactory] 未注册的路径效果逻辑类型", new ReadOnlySpan<(string, object)>(("LogicType", (object)logicType)));
		return null;
	}
}
