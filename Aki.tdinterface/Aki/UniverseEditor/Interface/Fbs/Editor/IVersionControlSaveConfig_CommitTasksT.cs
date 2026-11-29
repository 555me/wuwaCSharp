using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IVersionControlSaveConfig_CommitTasksT
{
	public int SwarmId { get; set; }

	public int ChangeListId { get; set; }

	public IVersionControlSaveConfig_CommitTasks_SwarmRequestStatusT SwarmRequestStatus { get; set; }

	public List<string> SwarmPassDiffFiles { get; set; }

	public List<string> SwarmPassOccupiedFiles { get; set; }

	public bool IsUpdatingSwarmPassFiles { get; set; }

	public List<string> Files { get; set; }

	public long Timestamp { get; set; }

	public IVersionControlSaveConfig_CommitTasksT()
	{
		SwarmId = 0;
		ChangeListId = 0;
		SwarmRequestStatus = null;
		SwarmPassDiffFiles = null;
		SwarmPassOccupiedFiles = null;
		IsUpdatingSwarmPassFiles = false;
		Files = null;
		Timestamp = 0L;
	}
}
