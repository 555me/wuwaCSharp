using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackMarkManager
{
	private int MarkId;

	private readonly Dictionary<int, QuickHackMarkInstance> EntityMarksMap = new Dictionary<int, QuickHackMarkInstance>();

	public void StartMark(EntityHandle entityHandle, double uploadTime, double duration, string iconPath)
	{
		int num = ++MarkId;
		QuickHackMarkInstance quickHackMarkInstance = new QuickHackMarkInstance();
		quickHackMarkInstance.StartMark(num, entityHandle, uploadTime, duration, iconPath);
		EntityMarksMap[num] = quickHackMarkInstance;
		EventSystem.Instance.Emit(EEventName.OnQuickHackStartMark, quickHackMarkInstance);
	}

	public IEnumerable<QuickHackMarkInstance> GetMarks()
	{
		return EntityMarksMap.Values;
	}

	public void Clear()
	{
		foreach (QuickHackMarkInstance value in EntityMarksMap.Values)
		{
			value.ClearMark();
		}
		EntityMarksMap.Clear();
	}

	public void UpdateMarks()
	{
		if (EntityMarksMap.Count <= 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (var (item, quickHackMarkInstance2) in EntityMarksMap)
		{
			quickHackMarkInstance2.UpdateMark();
			if (quickHackMarkInstance2.IsFinish())
			{
				list.Add(item);
			}
		}
		foreach (int item2 in list)
		{
			EntityMarksMap.Remove(item2);
		}
	}
}
