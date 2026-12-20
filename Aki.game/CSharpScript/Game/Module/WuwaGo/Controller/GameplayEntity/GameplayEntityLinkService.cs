using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

public class GameplayEntityLinkService(WuWaGoGameData gameData) : IGameplayEntityLinkService
{
	private readonly Dictionary<int, bool> PressureTriggerGroupPressedState = new Dictionary<int, bool>();

	public IReadOnlyList<int> GetLinkedGroupPbDataIds(int sourcePbDataId)
	{
		return gameData.GetLinkedGameplayEntityGroupPbDataIds(sourcePbDataId);
	}

	public int GetLinkedGroupRootPbDataId(int sourcePbDataId)
	{
		return gameData.GetLinkedGameplayEntityGroupRootPbDataId(sourcePbDataId);
	}

	public IReadOnlyList<ActionInfo> FilterLinkedActionList(int sourcePbDataId, IReadOnlyList<ActionInfo> actionList)
	{
		return gameData.FilterLinkedGameplayEntityActionList(sourcePbDataId, actionList);
	}

	public void SyncLinkedEntityState(int sourcePbDataId, EGameplayEntityState targetState)
	{
		foreach (int linkedGroupPbDataId in GetLinkedGroupPbDataIds(sourcePbDataId))
		{
			WuWaGoGameplayEntityBase gameplayEntityByPbDataId = gameData.GetGameplayEntityByPbDataId(linkedGroupPbDataId);
			if (gameplayEntityByPbDataId == null)
			{
				Log.Instance.Warn((ELogModule)351, (ELogAuthor)19, "联通机关同步失败，目标实体不存在", new ReadOnlySpan<(string, object)>(("pbDataId", (object)linkedGroupPbDataId)));
			}
			else
			{
				gameplayEntityByPbDataId.SetState(targetState);
			}
		}
	}

	public void OnRollbackRestore()
	{
		RebuildPressureTriggerGroupPressedState();
	}

	public (bool, IReadOnlyList<ActionInfo>)? ConsumePressureTriggerGroupChange(int sourcePbDataId)
	{
		if (!(gameData.GetGameplayEntityByPbDataId(sourcePbDataId) is WuWaGoPressureTriggerEntity wuWaGoPressureTriggerEntity))
		{
			Log.Instance.Warn((ELogModule)351, (ELogAuthor)19, "联通压力板结算失败，源实体类型不正确", new ReadOnlySpan<(string, object)>(("pbDataId", (object)sourcePbDataId)));
			return null;
		}
		int linkedGroupRootPbDataId = GetLinkedGroupRootPbDataId(sourcePbDataId);
		bool flag = PressureTriggerGroupPressedState.TryGetValue(linkedGroupRootPbDataId, out var value) & value;
		bool flag2 = IsPressureTriggerGroupPressed(sourcePbDataId);
		PressureTriggerGroupPressedState[linkedGroupRootPbDataId] = flag2;
		SyncLinkedEntityState(sourcePbDataId, (!flag2) ? EGameplayEntityState.Normal : EGameplayEntityState.Activated);
		if (!flag & flag2)
		{
			return (true, FilterLinkedActionList(sourcePbDataId, wuWaGoPressureTriggerEntity.EnterActionList));
		}
		if (flag && !flag2)
		{
			return (false, FilterLinkedActionList(sourcePbDataId, wuWaGoPressureTriggerEntity.ExitActionList));
		}
		return null;
	}

	private void RebuildPressureTriggerGroupPressedState()
	{
		PressureTriggerGroupPressedState.Clear();
		IReadOnlyList<WuWaGoGameplayEntityBase> gameplayEntitiesByType = gameData.GetGameplayEntitiesByType((EWuWaGoEntityType)3);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (WuWaGoGameplayEntityBase item in gameplayEntitiesByType)
		{
			if (item is WuWaGoPressureTriggerEntity { Dirty: not false } wuWaGoPressureTriggerEntity)
			{
				hashSet.Add(GetLinkedGroupRootPbDataId(wuWaGoPressureTriggerEntity.EntityPbDataId));
			}
		}
		foreach (WuWaGoGameplayEntityBase item2 in gameplayEntitiesByType)
		{
			if (item2 is WuWaGoPressureTriggerEntity)
			{
				int linkedGroupRootPbDataId = GetLinkedGroupRootPbDataId(item2.EntityPbDataId);
				if (!hashSet.Contains(linkedGroupRootPbDataId) && !(PressureTriggerGroupPressedState.TryGetValue(linkedGroupRootPbDataId, out var value) & value))
				{
					bool value2 = IsPressureTriggerGroupPressed(item2.EntityPbDataId);
					PressureTriggerGroupPressedState[linkedGroupRootPbDataId] = value2;
				}
			}
		}
	}

	private bool IsPressureTriggerGroupPressed(int sourcePbDataId)
	{
		foreach (int linkedGroupPbDataId in GetLinkedGroupPbDataIds(sourcePbDataId))
		{
			if (gameData.GetGameplayEntityByPbDataId(linkedGroupPbDataId) is WuWaGoPressureTriggerEntity { IsOccupied: not false })
			{
				return true;
			}
		}
		return false;
	}
}
