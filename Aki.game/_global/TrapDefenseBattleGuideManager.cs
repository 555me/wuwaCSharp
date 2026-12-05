using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

public class TrapDefenseBattleGuideManager : IStaticVariableResetter
{
	private static Dictionary<ETrapDefensePlayerOperationType, TrapDefenseBattleGuideData> CurrentDataMap;

	static TrapDefenseBattleGuideManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CurrentDataMap = new Dictionary<ETrapDefensePlayerOperationType, TrapDefenseBattleGuideData>();
	}

	public static void ResetStaticDefaultValue()
	{
		CurrentDataMap = null;
	}

	public static void Initialize()
	{
	}

	public static void Clear()
	{
		CurrentDataMap.Clear();
	}

	public static void RegisterBehaviorTreeGuideData(TrapDefensePlayerOperationConstraint param)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (param.IsConstrained)
		{
			Log.Instance.Info((ELogModule)281, (ELogAuthor)10, "注册塔防行为约束", new ReadOnlySpan<(string, object)>(("Type", (object)param.DisableOperation.Type)));
			TrapDefenseBattleGuideData trapDefenseBattleGuideData = new TrapDefenseBattleGuideData();
			trapDefenseBattleGuideData.BanType = param.DisableOperation.Type;
			trapDefenseBattleGuideData.Tips = param.TidPromptTxt;
			CurrentDataMap[param.DisableOperation.Type] = trapDefenseBattleGuideData;
		}
		else
		{
			Log.Instance.Info((ELogModule)281, (ELogAuthor)10, "删除塔防行为约束", new ReadOnlySpan<(string, object)>(("Type", (object)param.DisableOperation.Type)));
			CurrentDataMap.Remove(param.DisableOperation.Type);
		}
	}

	public static bool CheckCanExecuteAndShowFailTips(ETrapDefensePlayerOperationType type)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentDataMap.Count <= 0)
		{
			return true;
		}
		if (CurrentDataMap.TryGetValue(type, out TrapDefenseBattleGuideData value))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(value.Tips);
			return false;
		}
		return true;
	}
}
