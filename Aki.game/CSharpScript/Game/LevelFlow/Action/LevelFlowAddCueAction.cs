using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowAddCueAction : LevelFlowActionBase
{
	public int EntityId;

	public bool IsFloater;

	public List<long> CueIdList = new List<long>();

	public LevelFlowAddCueAction Init(int entityId, List<long> cueIdList, bool isFloater = false)
	{
		EntityId = entityId;
		CueIdList = cueIdList;
		IsFloater = isFloater;
		return this;
	}

	protected override void OnExecute()
	{
		EntityHandle entityHandle = ((!IsFloater) ? CreatureModel.Instance.GetEntityById(EntityId) : FollowUtils.GetPlayerFollowShooter(CreatureModel.Instance.GetPlayerId()));
		if (entityHandle == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "Entity加载超时或已被移除", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
			return;
		}
		WorldEntity entity = entityHandle.Entity;
		if (entity == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "未找到实体", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
			return;
		}
		BaseGameplayCueComponent component = ((Entity)entity).GetComponent<BaseGameplayCueComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "实体没有BaseGameplayCueComponent", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
			return;
		}
		foreach (long cueId in CueIdList)
		{
			component.AddCue(cueId);
		}
		FinishExecute(isSuccess: true);
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		buffer[2] = ("EntityId", EntityId);
		buffer[3] = ("CueIdList", string.Join(",", CueIdList));
		instance.Info((ELogModule)278, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
