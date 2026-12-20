using System;
using System.Collections.Generic;

namespace Aki.Game.Module.WantedCriminal;

[Model(0)]
public class WantedCriminalModel : ModelBase
{
	private readonly Dictionary<int, WantedItemRecord> Records = new Dictionary<int, WantedItemRecord>();

	private static WantedCriminalModel? _Instance;

	public static WantedCriminalModel Instance => _Instance;

	protected override bool OnClear()
	{
		Records.Clear();
		return true;
	}

	internal void ApplyObtainRecords(IEnumerable<WantedItemRecord> records)
	{
		foreach (WantedItemRecord record in records)
		{
			Records[record.ItemId] = record;
		}
	}

	public WantedProgressInfo GetProgress()
	{
		int num = 0;
		int num2 = 0;
		foreach (WantedItemRecord value in Records.Values)
		{
			int num3 = ((value.TotalCount > 0) ? Math.Min(value.ObtainCount, value.TotalCount) : value.ObtainCount);
			num += num3;
			num2 += value.TotalCount;
		}
		return new WantedProgressInfo
		{
			Current = num,
			Total = num2
		};
	}

	public WantedItemRecord? GetRecord(int itemId)
	{
		if (!Records.TryGetValue(itemId, out var value))
		{
			return null;
		}
		return value;
	}

	public bool IsWantedCriminalFinished()
	{
		return QuestNewModel.Instance.CheckQuestFinished(303750002);
	}

	public static WantedCriminalModel GetOrCreateInstance()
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
		_Instance = new WantedCriminalModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WantedCriminalModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
