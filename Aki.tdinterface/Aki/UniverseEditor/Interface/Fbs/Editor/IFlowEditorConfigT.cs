namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IFlowEditorConfigT
{
	public string CsvExportPath { get; set; }

	public string CsvImportPath { get; set; }

	public string PlotRootDir { get; set; }

	public bool IsVerbose { get; set; }

	public bool ShowActionFilter { get; set; }

	public bool ShowTextHiddenStatus { get; set; }

	public bool ShowLookAtDebugArrow { get; set; }

	public byte NullMask { get; set; }

	public IFlowEditorConfigT()
	{
		CsvExportPath = null;
		CsvImportPath = null;
		PlotRootDir = null;
		IsVerbose = false;
		ShowActionFilter = false;
		ShowTextHiddenStatus = false;
		ShowLookAtDebugArrow = false;
		NullMask = 0;
	}
}
