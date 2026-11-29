namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IVersionControlSaveConfig_CommitTasks_SwarmRequestStatusT
{
	public int SwarmState { get; set; }

	public string SwarmRequestInvalidMsg { get; set; }

	public IVersionControlSaveConfig_CommitTasks_SwarmRequestStatusT()
	{
		SwarmState = 0;
		SwarmRequestInvalidMsg = null;
	}
}
