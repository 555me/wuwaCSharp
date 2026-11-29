using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventAddBuffToPlayer : LevelEventAddBuffClientPrePerformance
{
	public LevelEventAddBuffToPlayer(int id)
		: base(id)
	{
	}

	protected override EntityHandle? GetTargetEntity(TriggerContext context)
	{
		if (GameModeModel.Instance.IsMulti && !CreatureModel.Instance.IsMyWorld())
		{
			return null;
		}
		switch (SceneTeamModel.Instance.CurrentGroupType)
		{
		case ETeamGroupType.Battle:
			return SceneTeamModel.Instance.GetCurrentEntity;
		case ETeamGroupType.Phantom:
			return SceneTeamModel.Instance.GetCurrentEntity;
		case ETeamGroupType.Plot:
		case ETeamGroupType.Performance:
			Log.Instance.Warn((ELogModule)122, (ELogAuthor)73, "[" + GetDebugName() + "] 剧情、玩法演出编队类型角色触发了实体的TriggerComponent，不合理", new ReadOnlySpan<(string, object)>(("context", (object)context)));
			break;
		}
		return null;
	}

	protected override List<long> GetBuffIds(ActionParams inParams)
	{
		return ((AddBuffToPlayer)((inParams is AddBuffToPlayer) ? inParams : null)).BuffIds;
	}
}
