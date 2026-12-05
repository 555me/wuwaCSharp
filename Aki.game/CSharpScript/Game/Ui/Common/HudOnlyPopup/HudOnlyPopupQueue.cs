using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Ui.Common.HudOnlyPopup;

public class HudOnlyPopupQueue
{
	private readonly List<HudOnlyPopupTask> Tasks = new List<HudOnlyPopupTask>();

	public bool IsEmpty => Tasks.Count == 0;

	public int Length => Tasks.Count;

	public void Push(HudOnlyPopupTask task)
	{
		if (task.DedupKey != null && HasKey(task.DedupKey))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ViewName", task.ViewName);
			buffer[1] = ("DedupKey", task.DedupKey);
			instance.Info((ELogModule)40, (ELogAuthor)108, "[HudOnlyPopup] 重复任务跳过", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Tasks.Add(task);
		}
	}

	public HudOnlyPopupTask? Shift()
	{
		if (Tasks.Count == 0)
		{
			return null;
		}
		HudOnlyPopupTask result = Tasks[0];
		Tasks.RemoveAt(0);
		return result;
	}

	public bool RemoveByKey(string dedupKey)
	{
		for (int i = 0; i < Tasks.Count; i++)
		{
			if (Tasks[i].DedupKey == dedupKey)
			{
				Tasks.RemoveAt(i);
				return true;
			}
		}
		return false;
	}

	public void Clear()
	{
		Tasks.Clear();
	}

	private bool HasKey(string dedupKey)
	{
		foreach (HudOnlyPopupTask task in Tasks)
		{
			if (task.DedupKey == dedupKey)
			{
				return true;
			}
		}
		return false;
	}
}
