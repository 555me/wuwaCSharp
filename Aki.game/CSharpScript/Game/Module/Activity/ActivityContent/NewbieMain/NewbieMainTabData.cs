using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain;

public class NewbieMainTabData
{
	public readonly int TabId;

	private HashSet<int> CompletedTaskIdsInternal = new HashSet<int>();

	public NewbieMainTabData(int tabId)
	{
		TabId = tabId;
	}

	public void SetCompletedTaskIds(IEnumerable<int> ids)
	{
		CompletedTaskIdsInternal = new HashSet<int>(ids);
	}

	public bool IsTaskCompleted(int taskId)
	{
		return CompletedTaskIdsInternal.Contains(taskId);
	}

	public HashSet<int> GetCompletedTaskIds()
	{
		return CompletedTaskIdsInternal;
	}

	public int GetCompletedTaskCount()
	{
		return CompletedTaskIdsInternal.Count;
	}
}
