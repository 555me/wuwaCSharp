using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.NPC.SimpleNpcFlow;
using UnrealEngine;

public class SimpleNpcFlowConditionChecker : IStaticVariableResetter
{
	private static HashSet<int>? _firstMap;

	private static HashSet<int> FirstMap => _firstMap;

	static SimpleNpcFlowConditionChecker()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static int GetFlowActorIndex(int whoId)
	{
		return whoId switch
		{
			140 => 0, 
			141 => 1, 
			142 => 2, 
			143 => 3, 
			144 => 4, 
			145 => 5, 
			146 => 6, 
			147 => 7, 
			148 => 8, 
			149 => 9, 
			_ => -1, 
		};
	}

	public static bool CheckCondition(SimpleNpcFlowData config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return TEnumAsByte<ESimpleNpcFlowCheckType>.op_Implicit(config.CheckType) switch
		{
			ESimpleNpcFlowCheckType.下雨 => CheckRaining(config.CheckValue), 
			ESimpleNpcFlowCheckType.打雷 => CheckThundering(config.CheckValue), 
			ESimpleNpcFlowCheckType.清晨 => CheckDayState(ETodDayState.One), 
			ESimpleNpcFlowCheckType.上午 => CheckDayState(ETodDayState.Two), 
			ESimpleNpcFlowCheckType.下午 => CheckDayState(ETodDayState.Three), 
			ESimpleNpcFlowCheckType.晚上 => CheckDayState(ETodDayState.Four), 
			ESimpleNpcFlowCheckType.任务进行中 => CheckIsInQuest(config.CheckValue), 
			ESimpleNpcFlowCheckType.任务完成 => CheckQuestFinished(config.CheckValue), 
			_ => true, 
		};
	}

	private static bool CheckRaining(int checkValue)
	{
		return true;
	}

	private static bool CheckThundering(int checkValue)
	{
		return true;
	}

	private static bool CheckDayState(ETodDayState state)
	{
		return TimeOfDayModel.Instance.GameTime.DayState == state;
	}

	private static bool CheckIsInQuest(int questId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if (questId == 0)
		{
			return true;
		}
		return (int)QuestNewModel.Instance.GetQuestState(questId) == 2;
	}

	private static bool CheckQuestFinished(int questId)
	{
		if (questId == 0)
		{
			return true;
		}
		return QuestNewModel.Instance.CheckQuestFinished(questId);
	}

	public static bool CheckFirstEnter(int instanceId)
	{
		return !FirstMap.Contains(instanceId);
	}

	public static void SetFirstEnter(int instanceId)
	{
		FirstMap.Add(instanceId);
	}

	public static void CreateStaticDefaultValue()
	{
		_firstMap = new HashSet<int>();
	}

	public static void ResetStaticDefaultValue()
	{
		_firstMap = null;
	}
}
