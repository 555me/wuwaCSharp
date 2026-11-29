using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionRegData
{
	public LevelConditionGroupRegData Owner;

	public Condition ConditionConfig;

	public List<EEventName> EventNames;

	public bool ConditionReached;

	private Stat? OnEventInvokeCheckStat;

	public LevelConditionRegData(LevelConditionGroupRegData owner, Condition conditionConfig, List<EEventName> eventNames)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected Obj, but got Unknown
		Owner = owner;
		ConditionConfig = conditionConfig;
		EventNames = eventNames;
		string type = ConditionConfig.Type;
		if (type == ELevelGeneralCondition.PawnInRange.ToEnumString())
		{
			string limitParams = ConditionConfig.GetLimitParams("PawnId");
			float range = float.Parse(ConditionConfig.GetLimitParams("Distance"));
			LevelConditionRegistry.Instance.AddPawnInRangeMap(limitParams, range);
		}
		if (type == ELevelGeneralCondition.CheckRangeByPbDataId.ToEnumString())
		{
			string limitParams2 = ConditionConfig.GetLimitParams("PbDataId");
			float range2 = float.Parse(ConditionConfig.GetLimitParams("Distance"));
			LevelConditionRegistry.Instance.AddPbDataInRangeMap(int.Parse(limitParams2), range2);
		}
		if (type == ELevelGeneralCondition.CheckCharacterMotionState.ToEnumString())
		{
			LevelConditionCheckCharacterMotionState.RegisterEvents(OnEventInvokeCheck);
			return;
		}
		if (type == ELevelGeneralCondition.CheckCharacterTagsRestrict.ToEnumString())
		{
			LevelConditionCheckCharacterTagsRestrict.RegisterEvents(ConditionConfig, OnEventInvokeCheck);
			return;
		}
		for (int i = 0; i < EventNames.Count; i++)
		{
			EEventName eEventName = EventNames[i];
			switch (eEventName)
			{
			case EEventName.OnGlobalGameplayTagChanged:
				AbilityEvent.Instance.Add(SceneTeam.Scene, EAbilityEventName.OnGameplayTagChanged, GameplayTagUtils.GetTagIdByName(ConditionConfig.GetLimitParams("Tag")), new Action<int, int, int, int>(OnGlobalGameplayTagChanged));
				continue;
			case EEventName.OnEntityFightByBpType:
				if (type == ELevelGeneralCondition.FightWithMonster.ToEnumString())
				{
					string limitParams3 = ConditionConfig.GetLimitParams("MonsterId");
					if (limitParams3 == null)
					{
						Log.Instance.Error((ELogModule)123, (ELogAuthor)16, $"配置错误！条件{ConditionConfig.Id}的MonsterId参数不符合条件类型{ELevelGeneralCondition.FightWithMonster}的定义", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						EventSystem.Instance.AddWithCondition(EEventName.OnEntityFightByBpType, OnEntityFightByBpType, limitParams3);
					}
					continue;
				}
				break;
			}
			EventSystem.Instance.Add(eEventName, OnEventInvokeCheck);
		}
	}

	private void OnGlobalGameplayTagChanged(int entityId, int gameplayTagId, int originTagCount, int newTagCount)
	{
		OnEventInvokeCheck(entityId, gameplayTagId, originTagCount, newTagCount);
	}

	private void OnEntityFightByBpType(string blueprintType)
	{
		OnEventInvokeCheck(blueprintType);
	}

	public void Destroy()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected Obj, but got Unknown
		if (ConditionConfig.Type == ELevelGeneralCondition.PawnInRange.ToEnumString())
		{
			string limitParams = ConditionConfig.GetLimitParams("PawnId");
			LevelConditionRegistry.Instance.RemovePawnInRangeMap(limitParams);
		}
		if (ConditionConfig.Type == ELevelGeneralCondition.CheckRangeByPbDataId.ToEnumString())
		{
			string limitParams2 = ConditionConfig.GetLimitParams("PbDataId");
			LevelConditionRegistry.Instance.RemovePbDataInRangeMap(int.Parse(limitParams2));
		}
		if (ConditionConfig.Type == ELevelGeneralCondition.CheckCharacterMotionState.ToEnumString())
		{
			LevelConditionCheckCharacterMotionState.UnRegisterEvents(OnEventInvokeCheck);
			return;
		}
		if (ConditionConfig.Type == ELevelGeneralCondition.CheckCharacterTagsRestrict.ToEnumString())
		{
			LevelConditionCheckCharacterTagsRestrict.UnRegisterEvents(ConditionConfig, OnEventInvokeCheck);
			return;
		}
		for (int i = 0; i < EventNames.Count; i++)
		{
			EEventName eEventName = EventNames[i];
			switch (eEventName)
			{
			case EEventName.OnGlobalGameplayTagChanged:
				AbilityEvent.Instance.Remove(SceneTeam.Scene, EAbilityEventName.OnGameplayTagChanged, GameplayTagUtils.GetTagIdByName(ConditionConfig.GetLimitParams("Tag")), new Action<int, int, int, int>(OnGlobalGameplayTagChanged));
				continue;
			case EEventName.OnEntityFightByBpType:
				if (ConditionConfig.Type == ELevelGeneralCondition.FightWithMonster.ToEnumString())
				{
					string limitParams3 = ConditionConfig.GetLimitParams("MonsterId");
					if (limitParams3 == null)
					{
						Log.Instance.Error((ELogModule)123, (ELogAuthor)16, $"配置错误！条件{ConditionConfig.Id}的MonsterId参数不符合条件类型{ELevelGeneralCondition.FightWithMonster}的定义", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						EventSystem.Instance.RemoveWithCondition(EEventName.OnEntityFightByBpType, OnEntityFightByBpType, limitParams3);
					}
					continue;
				}
				break;
			}
			EventSystem.Instance.Remove(eEventName, OnEventInvokeCheck);
		}
	}

	private void OnEventInvokeCheck(params object[] eventArgs)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (OnEventInvokeCheckStat == null)
		{
			OnEventInvokeCheckStat = Stat.CreateNoFlameGraph("OnEventInvokeCheckStat_" + ConditionConfig.Type, "", "");
		}
		try
		{
			bool conditionReached = ConditionReached;
			bool flag = LevelGeneralController.Instance.HandleCondition(ConditionConfig, null, Owner.ConditionGroupId.ToString(), eventArgs);
			if (conditionReached != flag)
			{
				ConditionReached = flag;
				if (flag)
				{
					Owner.CheckReached();
				}
			}
		}
		finally
		{
		}
	}
}
