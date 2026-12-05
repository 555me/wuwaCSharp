using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.LevelConditions;

[Controller(0)]
public class RandomPlotController : ControllerBase
{
	private static RandomPlotController? _Instance;

	public static RandomPlotController Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Add<int, int>(EEventName.OnInstanceChange, OnInstanceChange);
		IReadOnlyList<InstanceRandomPlot> configList = ConfigInstanceRandomPlotAll.GetConfigList(true);
		if (configList != null)
		{
			Dictionary<int, int[]> instanceTriggerGroupMap = RandomPlotModel.Instance.InstanceTriggerGroupMap;
			foreach (InstanceRandomPlot item in configList)
			{
				InstanceRandomPlot current = item;
				int[] activeTriggerGroupIdListArray = current.GetActiveTriggerGroupIdListArray();
				instanceTriggerGroupMap[current.InstId] = activeTriggerGroupIdListArray ?? Array.Empty<int>();
			}
		}
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.OnInstanceChange, OnInstanceChange);
		ClearAllCondition();
		RandomPlotModel.Instance.RandomPlotMap.Clear();
		RandomPlotModel.Instance.InstanceTriggerGroupMap.Clear();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		RandomPlotModel.Instance.RandomPlotMap.Clear();
		return true;
	}

	private void OnInstanceChange(int oldInstanceId, int newInstanceId)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (oldInstanceId == newInstanceId)
		{
			return;
		}
		ClearAllCondition();
		if (!RandomPlotModel.Instance.InstanceTriggerGroupMap.TryGetValue(newInstanceId, out int[] value) || value == null || value.Length == 0)
		{
			return;
		}
		Dictionary<int, IRandomPlotCondition> dictionary = new Dictionary<int, IRandomPlotCondition>();
		RandomPlotModel.Instance.InstanceConditionMap = dictionary;
		int[] array = value;
		for (int i = 0; i < array.Length; i++)
		{
			IReadOnlyList<RandomPlotTrigger> configList = ConfigRandomPlotTriggerByTriggerGroupId.GetConfigList(array[i], true);
			if (configList == null)
			{
				continue;
			}
			foreach (RandomPlotTrigger item in configList)
			{
				RandomPlotTrigger current = item;
				int id = current.Id;
				if (!dictionary.ContainsKey(id))
				{
					int triggerCondition = current.TriggerCondition;
					bool resetCondition = current.ResetCondition;
					ConditionPassCallback conditionPassCallback = new ConditionPassCallback(OnConditionPass, new object[3] { current.RandomPlotId, resetCondition, id });
					LevelConditionRegistry.Instance.RegisterConditionGroup(triggerCondition, conditionPassCallback);
					dictionary[id] = new RandomPlotCondition
					{
						ConditionGroupId = triggerCondition,
						Callback = conditionPassCallback
					};
				}
			}
		}
	}

	private void OnConditionPass(object[]? parameters)
	{
		if (parameters == null)
		{
			return;
		}
		int randomPlotId = (int)parameters[0];
		PlayRandomPlot(randomPlotId);
		if ((bool)parameters[1])
		{
			int key = (int)parameters[2];
			Dictionary<int, IRandomPlotCondition> instanceConditionMap = RandomPlotModel.Instance.InstanceConditionMap;
			if (instanceConditionMap != null && instanceConditionMap.TryGetValue(key, out var value) && value != null)
			{
				int conditionGroupId = value.ConditionGroupId;
				ConditionPassCallback callback = value.Callback;
				LevelConditionRegistry.Instance.UnRegisterConditionGroup(conditionGroupId, callback);
				LevelConditionRegistry.Instance.RegisterConditionGroup(conditionGroupId, callback);
			}
		}
	}

	public void PlayRandomPlot(int randomPlotId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (!RandomPlotModel.Instance.RandomPlotMap.TryGetValue(randomPlotId, out RandomPlotItem value))
		{
			Nullable config = ConfigRandomPlotById.GetConfig(randomPlotId, true);
			if (!config.HasValue)
			{
				return;
			}
			value = RandomPlotItem.Create(config.Value);
			RandomPlotModel.Instance.RandomPlotMap[randomPlotId] = value;
		}
		value.PlayRandomPlot();
	}

	private void ClearAllCondition()
	{
		Dictionary<int, IRandomPlotCondition> instanceConditionMap = RandomPlotModel.Instance.InstanceConditionMap;
		if (instanceConditionMap != null)
		{
			foreach (IRandomPlotCondition value in instanceConditionMap.Values)
			{
				LevelConditionRegistry.Instance.UnRegisterConditionGroup(value.ConditionGroupId, value.Callback);
			}
			instanceConditionMap.Clear();
		}
		RandomPlotModel.Instance.InstanceConditionMap = null;
	}

	public static RandomPlotController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new RandomPlotController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RandomPlotController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
