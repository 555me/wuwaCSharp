namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IEditorArgConfigT
{
	public string ExecCmds { get; set; }

	public string LocalGameServerStartPort { get; set; }

	public string LocalGameServerNode { get; set; }

	public string TsEditorServicePort { get; set; }

	public string IgnoreStartupCheck { get; set; }

	public string DisablePopEditorSaviorOnError { get; set; }

	public string DisableAutoStartServer { get; set; }

	public string UseTemp { get; set; }

	public string PipelineServerLogStamp { get; set; }

	public IEditorArgConfigT()
	{
		ExecCmds = null;
		LocalGameServerStartPort = null;
		LocalGameServerNode = null;
		TsEditorServicePort = null;
		IgnoreStartupCheck = null;
		DisablePopEditorSaviorOnError = null;
		DisableAutoStartServer = null;
		UseTemp = null;
		PipelineServerLogStamp = null;
	}
}
