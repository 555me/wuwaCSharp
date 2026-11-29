using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IVersionControlSaveConfigT
{
	public bool IsSwarmPassAutoSync { get; set; }

	public List<ICommitLogT> CommitLogs { get; set; }

	public string CommitLogInputCache { get; set; }

	public List<string> IgnoreCols { get; set; }

	public bool IsFastScan { get; set; }

	public ISpecificLevelScanDataT SpecificLevelScanData { get; set; }

	public ICustomScanDirectoryDataT CustomScanDirectoryData { get; set; }

	public List<IVersionControlSaveConfig_CommitTasksT> CommitTasks { get; set; }

	public byte NullMask { get; set; }

	public IVersionControlSaveConfigT()
	{
		IsSwarmPassAutoSync = false;
		CommitLogs = null;
		CommitLogInputCache = null;
		IgnoreCols = null;
		IsFastScan = false;
		SpecificLevelScanData = null;
		CustomScanDirectoryData = null;
		CommitTasks = null;
		NullMask = 0;
	}
}
