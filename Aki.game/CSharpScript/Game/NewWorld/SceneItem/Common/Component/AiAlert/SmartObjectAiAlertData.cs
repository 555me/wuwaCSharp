using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Core.Extension;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component.AiAlert;

public class SmartObjectAiAlertData
{
	private readonly Dictionary<int, Entity> AlertEntities = new Dictionary<int, Entity>();

	private readonly Dictionary<int, int> SelfStateAlertMap = new Dictionary<int, int>();

	private bool IsCharacterMoving;

	private int CurrentSelfStateAlert;

	private int CurrentSelfStateId;

	public readonly AiAlertNotifyComponent Config;

	public SmartObjectAiAlertData(AiAlertNotifyComponent config)
	{
		Config = config;
		List<IStateAlert> selfStateAlert = config.ExtraAiAlert.SelfStateAlert;
		if (selfStateAlert == null)
		{
			return;
		}
		foreach (IStateAlert item in selfStateAlert)
		{
			SelfStateAlertMap[GameplayTagUtils.GetTagIdByName(item.State)] = item.Alert;
		}
	}

	public void AddAlertEntity(Entity entity)
	{
		AlertEntities[((ObjectBase)entity).Id] = entity;
	}

	public void RemoveAlertEntity(int entityId)
	{
		AlertEntities.Remove(entityId);
	}

	public IReadOnlyCollection<Entity> GetAlertEntities()
	{
		return AlertEntities.Values;
	}

	public void SetCharacterMoving(bool isMoving)
	{
		IsCharacterMoving = isMoving;
	}

	public bool GetIsCharacterMoving()
	{
		return IsCharacterMoving;
	}

	public void InitializeSelfStateAlert(int stateId)
	{
		CurrentSelfStateId = stateId;
		CurrentSelfStateAlert = 0;
	}

	public bool UpdateSelfStateAlert(int stateId)
	{
		if (CurrentSelfStateId == stateId)
		{
			return false;
		}
		CurrentSelfStateId = stateId;
		CurrentSelfStateAlert += DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)SelfStateAlertMap, stateId).GetValueOrDefault();
		return true;
	}

	public int GetSelfStateAlertRate()
	{
		return CurrentSelfStateAlert;
	}

	public int GetAlertRate()
	{
		IExtraAiAlert extraAiAlert = Config.ExtraAiAlert;
		if (!IsCharacterMoving)
		{
			return extraAiAlert.StopAlert.GetValueOrDefault();
		}
		return extraAiAlert.MoveAlert.GetValueOrDefault();
	}

	public void ResetRuntimeData()
	{
		AlertEntities.Clear();
		IsCharacterMoving = false;
		CurrentSelfStateAlert = 0;
		CurrentSelfStateId = 0;
	}

	public void Clear()
	{
		ResetRuntimeData();
		SelfStateAlertMap.Clear();
	}
}
