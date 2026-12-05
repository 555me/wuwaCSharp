using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class DailyTaskModel : ModelBase
{
	private Dictionary<int, DailyQuest>? DailyQuestMap;

	private static DailyTaskModel? _Instance;

	public static DailyTaskModel Instance => _Instance;

	protected override bool OnInit()
	{
		DailyQuestMap = new Dictionary<int, DailyQuest>();
		return true;
	}

	protected override bool OnClear()
	{
		DailyQuestMap?.Clear();
		DailyQuestMap = null;
		return true;
	}

	public Dictionary<int, DailyQuest>? GetAllDailyQuest()
	{
		return DailyQuestMap;
	}

	public List<int> GetDailyTaskCorrelativeEntities()
	{
		List<int> list = new List<int>();
		foreach (DailyQuest value in DailyQuestMap.Values)
		{
			IReadOnlyList<int> currentCorrelativeEntities = value.GetCurrentCorrelativeEntities();
			if (currentCorrelativeEntities == null)
			{
				continue;
			}
			foreach (int item in currentCorrelativeEntities)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void AddDailyQuest(DailyQuest quest)
	{
		if (quest != null)
		{
			DailyQuestMap[quest.Id] = quest;
			EventSystem.Instance.Emit(EEventName.DailyTaskChange);
		}
	}

	public void RemoveDailyQuest(int questId)
	{
		DailyQuestMap.Remove(questId);
	}

	public static DailyTaskModel GetOrCreateInstance()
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
		_Instance = new DailyTaskModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DailyTaskModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
