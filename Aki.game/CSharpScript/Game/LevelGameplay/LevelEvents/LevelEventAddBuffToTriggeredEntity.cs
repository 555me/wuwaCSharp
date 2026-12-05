using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventAddBuffToTriggeredEntity : LevelEventAddBuffClientPrePerformance
{
	public LevelEventAddBuffToTriggeredEntity(int id)
		: base(id)
	{
	}

	protected override EntityHandle? GetTargetEntity(TriggerContext context)
	{
		return GetOtherEntity(context);
	}

	protected override List<long> GetBuffIds(ActionParams inParams)
	{
		return ((AddBuffToTriggeredEntity)((inParams is AddBuffToTriggeredEntity) ? inParams : null)).BuffIds;
	}
}
