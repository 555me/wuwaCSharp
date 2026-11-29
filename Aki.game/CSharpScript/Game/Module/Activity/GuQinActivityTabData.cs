using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity;

public class GuQinActivityTabData
{
	public List<GuQinActivityTaskData> TaskList = new List<GuQinActivityTaskData>();

	public EGuQinActivityTabStatus GetStatus()
	{
		if (TaskList[0].GetStatus() == EGuQinActivityTaskStatus.Lock)
		{
			return EGuQinActivityTabStatus.Lock;
		}
		if (TaskList[TaskList.Count - 1].GetStatus() == EGuQinActivityTaskStatus.Completed)
		{
			return EGuQinActivityTabStatus.Completed;
		}
		return EGuQinActivityTabStatus.Progressing;
	}

	public string GetLockTip()
	{
		return TaskList[0].GetLockTip();
	}

	public bool GetIsRedDot()
	{
		foreach (GuQinActivityTaskData task in TaskList)
		{
			if (task.GetIsRedDot())
			{
				return true;
			}
		}
		return false;
	}
}
