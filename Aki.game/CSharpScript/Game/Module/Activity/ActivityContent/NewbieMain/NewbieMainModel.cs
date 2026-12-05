using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain;

[Model(0)]
public class NewbieMainModel : ModelBase
{
	private static NewbieMainModel? _Instance;

	public static NewbieMainModel Instance => _Instance;

	public NewbieMainTaskQuestInfo? GetFirstUncompletedTask(NewbieMainActTab tabConfig, NewbieMainTabData tabData)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NewbieMainActTask> readOnlyList = NewbieMainConfig.Instance?.GetTabTaskListByTabId(tabConfig.Id);
		if (readOnlyList == null)
		{
			return null;
		}
		QuestNewModel instance = QuestNewModel.Instance;
		foreach (NewbieMainActTask item in readOnlyList)
		{
			NewbieMainActTask current = item;
			if (tabData.IsTaskCompleted(current.Id))
			{
				continue;
			}
			for (int i = 0; i < current.QuestLength; i++)
			{
				int questId = current.Quest(i);
				if ((int)instance.GetQuestState(questId) != 3)
				{
					return new NewbieMainTaskQuestInfo
					{
						Task = current,
						QuestId = questId
					};
				}
			}
		}
		return null;
	}

	public int GetTabTasksCount(int tabId)
	{
		IReadOnlyList<NewbieMainActTask> readOnlyList = NewbieMainConfig.Instance?.GetTabTaskListByTabId(tabId);
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return 0;
		}
		return readOnlyList.Count;
	}

	public bool IsFirstQuestInActive(int tabId)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NewbieMainActTask> readOnlyList = NewbieMainConfig.Instance?.GetTabTaskListByTabId(tabId);
		int num = 0;
		if (readOnlyList != null && readOnlyList.Count > 0)
		{
			NewbieMainActTask val = readOnlyList[0];
			if (val.QuestLength > 0)
			{
				val = readOnlyList[0];
				num = val.Quest(0);
			}
		}
		if (num <= 0)
		{
			return false;
		}
		return (int)QuestNewModel.Instance.GetQuestState(num) == 0;
	}

	public int GetAcceptedTaskCount(int tabId, NewbieMainTabData tabData)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NewbieMainActTask> readOnlyList = NewbieMainConfig.Instance?.GetTabTaskListByTabId(tabId);
		if (readOnlyList == null)
		{
			return 0;
		}
		QuestNewModel instance = QuestNewModel.Instance;
		int num = 0;
		foreach (NewbieMainActTask item in readOnlyList)
		{
			NewbieMainActTask current = item;
			if (tabData.IsTaskCompleted(current.Id))
			{
				continue;
			}
			bool flag = false;
			for (int i = 0; i < current.QuestLength; i++)
			{
				if (instance.GetQuest(current.Quest(i)) != null)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				num++;
			}
		}
		return num;
	}

	public bool IsAllAcceptedTasksCompleted(int tabId, NewbieMainTabData tabData)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NewbieMainActTask> readOnlyList = NewbieMainConfig.Instance?.GetTabTaskListByTabId(tabId);
		if (readOnlyList == null)
		{
			return false;
		}
		QuestNewModel instance = QuestNewModel.Instance;
		foreach (NewbieMainActTask item in readOnlyList)
		{
			NewbieMainActTask current = item;
			bool flag = false;
			for (int i = 0; i < current.QuestLength; i++)
			{
				if (instance.GetQuest(current.Quest(i)) != null)
				{
					flag = true;
					break;
				}
			}
			if (flag && !tabData.IsTaskCompleted(current.Id))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsAllTasksCompleted(int tabId, NewbieMainTabData tabData)
	{
		IReadOnlyList<NewbieMainActTask> readOnlyList = NewbieMainConfig.Instance?.GetTabTaskListByTabId(tabId);
		if (readOnlyList == null)
		{
			return false;
		}
		return readOnlyList.Count == tabData.GetCompletedTaskCount();
	}

	public static NewbieMainModel GetOrCreateInstance()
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
		_Instance = new NewbieMainModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static NewbieMainModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
