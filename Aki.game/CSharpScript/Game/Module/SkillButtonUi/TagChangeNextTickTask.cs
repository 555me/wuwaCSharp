using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class TagChangeNextTickTask
{
	private readonly Dictionary<int, bool> TagChangeMap = new Dictionary<int, bool>();

	private TimerHandle? TagChangeWaitTimerId;

	private List<Action<Dictionary<int, bool>>>? CallbackList = new List<Action<Dictionary<int, bool>>>();

	public void TagChangeWaitNextTick(int gameplayTagId, bool bTagExist, Action<Dictionary<int, bool>> callback)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		TagChangeMap[gameplayTagId] = bTagExist;
		CallbackList.Add(callback);
		if (TagChangeWaitTimerId == null)
		{
			TagChangeWaitTimerId = TimerSystem.Instance.Next((TTimerAction)OnTagChangeWait, (Stat)null, (string)null);
		}
	}

	public void Clear()
	{
		if (TagChangeWaitTimerId != null && TimerSystem.Instance.Has(TagChangeWaitTimerId))
		{
			TimerSystem.Instance.Remove(TagChangeWaitTimerId);
		}
		TagChangeWaitTimerId = null;
		CallbackList.Clear();
		TagChangeMap.Clear();
		CallbackList = null;
	}

	private void OnTagChangeWait(float _)
	{
		TagChangeWaitTimerId = null;
		if (CallbackList.Count > 0)
		{
			foreach (Action<Dictionary<int, bool>> callback in CallbackList)
			{
				callback(TagChangeMap);
			}
		}
		CallbackList.Clear();
		TagChangeMap.Clear();
	}
}
