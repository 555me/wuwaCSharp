using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowRemoveCueAction : LevelFlowActionBase
{
	public int EntityId;

	public bool IsFloater;

	public List<long> CueIdList = new List<long>();

	public LevelFlowRemoveCueAction Init(int entityId, List<long> cueIdList, bool isFloater = false)
	{
		EntityId = entityId;
		IsFloater = isFloater;
		CueIdList = cueIdList;
		return this;
	}

	protected override void OnExecute()
	{
		EntityHandle entityHandle = ((!IsFloater) ? CreatureModel.Instance.GetEntityById(EntityId) : FollowUtils.GetPlayerFollowShooter(CreatureModel.Instance.GetPlayerId()));
		if (entityHandle == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "Entity加载超时或已被移除", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
			return;
		}
		WorldEntity entity = entityHandle.Entity;
		if (entity == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "未找到实体", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
			return;
		}
		BaseGameplayCueComponent component = ((Entity)entity).GetComponent<BaseGameplayCueComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "实体没有BaseGameplayCueComponent", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
			return;
		}
		foreach (long cueId in CueIdList)
		{
			component.RemoveCue(cueId);
		}
		FinishExecute(isSuccess: true);
	}
}
