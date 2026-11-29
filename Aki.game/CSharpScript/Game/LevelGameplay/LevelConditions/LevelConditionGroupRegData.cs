using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionGroupRegData
{
	public readonly int ConditionGroupId;

	private readonly bool ConditionRelation;

	private readonly HashSet<LevelConditionRegData> ConditionRegDataSet = new HashSet<LevelConditionRegData>();

	private readonly HashSet<ConditionPassCallback> ConditionPassCallbackSet = new HashSet<ConditionPassCallback>();

	public LevelConditionGroupRegData(int conditionGroupId)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		ConditionGroupId = conditionGroupId;
		Nullable config = ConfigConditionGroupById.GetConfig(ConditionGroupId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)125, (ELogAuthor)16, "初始化事件条件组时, 找不到条件组配置", new ReadOnlySpan<(string, object)>(("条件组Id", (object)ConditionGroupId)));
			return;
		}
		ConditionGroup value = config.Value;
		ConditionRelation = value.Relation == 1;
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = config.Value;
			if (num2 >= value.GroupIdLength)
			{
				break;
			}
			value = config.Value;
			Nullable config2 = ConfigConditionById.GetConfig(value.GroupId(num), true);
			if (config2.HasValue)
			{
				LevelConditionCenter instance = LevelConditionCenter.Instance;
				Condition value2 = config2.Value;
				List<EEventName> conditionEventNames = instance.GetConditionEventNames(value2.Type);
				if (conditionEventNames.Count != 0)
				{
					ConditionRegDataSet.Add(new LevelConditionRegData(this, config2.Value, conditionEventNames));
				}
			}
			num++;
		}
	}

	public bool IsValid()
	{
		return ConditionRegDataSet.Count > 0;
	}

	private void InvokeCallbacks()
	{
		foreach (ConditionPassCallback item in ConditionPassCallbackSet)
		{
			item.Callback?.Invoke(item.Params);
		}
	}

	public void CheckReached()
	{
		if (ConditionRelation)
		{
			foreach (LevelConditionRegData item in ConditionRegDataSet)
			{
				if (item.ConditionReached)
				{
					InvokeCallbacks();
					break;
				}
			}
			return;
		}
		foreach (LevelConditionRegData item2 in ConditionRegDataSet)
		{
			if (!item2.ConditionReached)
			{
				return;
			}
		}
		InvokeCallbacks();
	}

	public void AddCallBack(ConditionPassCallback conditionPassCallback)
	{
		ConditionPassCallbackSet.Add(conditionPassCallback);
	}

	public bool RemoveCallBack(ConditionPassCallback conditionPassCallback)
	{
		if (!ConditionPassCallbackSet.Remove(conditionPassCallback))
		{
			return false;
		}
		if (ConditionPassCallbackSet.Count > 0)
		{
			return false;
		}
		foreach (LevelConditionRegData item in ConditionRegDataSet)
		{
			item.Destroy();
		}
		ConditionRegDataSet.Clear();
		return true;
	}
}
