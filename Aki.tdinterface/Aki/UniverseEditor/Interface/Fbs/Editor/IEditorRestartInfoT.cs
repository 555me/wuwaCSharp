namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IEditorRestartInfoT
{
	public bool IsRestarting { get; set; }

	public bool IsUseIdleLoad { get; set; }

	public TEditorRestartReason Reason { get; set; }

	public long Timestamp { get; set; }

	public IEditorRestartInfoT()
	{
		IsRestarting = false;
		IsUseIdleLoad = false;
		Reason = TEditorRestartReason.ChangeMap;
		Timestamp = 0L;
	}
}
