using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IEditorStateT
{
	public bool IsNewJsonNameMode { get; set; }

	public long LastWorkSpaceCheckTimestamp { get; set; }

	public bool IsLoadingArchive { get; set; }

	public bool IsEnableBreakPoint { get; set; }

	public string PlannedBranch { get; set; }

	public List<string> AutoCaptureTree { get; set; }

	public bool IsShowIndividualOwner { get; set; }

	public bool IsEnableFlowEditorTreeView { get; set; }

	public bool HideMachineNotRegistedTip { get; set; }

	public bool IsDefaultAddPlotConfig { get; set; }

	public IEditorRestartInfoT EditorRestartInfo { get; set; }

	public IEditorStateT()
	{
		IsNewJsonNameMode = false;
		LastWorkSpaceCheckTimestamp = 0L;
		IsLoadingArchive = false;
		IsEnableBreakPoint = false;
		PlannedBranch = null;
		AutoCaptureTree = null;
		IsShowIndividualOwner = false;
		IsEnableFlowEditorTreeView = false;
		HideMachineNotRegistedTip = false;
		IsDefaultAddPlotConfig = false;
		EditorRestartInfo = null;
	}
}
