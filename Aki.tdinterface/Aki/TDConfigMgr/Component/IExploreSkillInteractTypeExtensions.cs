using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public static class IExploreSkillInteractTypeExtensions
{
	public static IReadOnlyList<ActionInfo> GetActions(this IExploreSkillInteractType p)
	{
		if (!(p is IExploreSkillPullGiant { Actions: var actions }))
		{
			if (!(p is IExploreSkillQuantumDiffusion exploreSkillQuantumDiffusion))
			{
				if (!(p is IExploreSkillCustom { Actions: var actions2 }))
				{
					if (!(p is IFoxJumpInteractPoint { Actions: var actions3 }))
					{
						if (!(p is IMonsterSummonInteractPoint monsterSummonInteractPoint))
						{
							if (!(p is IExploreSkillEavesdrop { Actions: var actions4 }))
							{
								if (!(p is IExploreSkillGraffitiPuzzle { Actions: var actions5 }))
								{
									throw new NotImplementedException("获取类型:" + p.GetType().Name + "的Actions的字段失败");
								}
								return actions5;
							}
							return actions4;
						}
						return monsterSummonInteractPoint.Actions;
					}
					return actions3;
				}
				return actions2;
			}
			return exploreSkillQuantumDiffusion.Actions;
		}
		return actions;
	}
}
