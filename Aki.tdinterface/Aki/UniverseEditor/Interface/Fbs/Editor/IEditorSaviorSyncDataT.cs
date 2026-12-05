namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IEditorSaviorSyncDataT
{
	public EP4SyncMethodType Type { get; set; }

	public string ClientName { get; set; }

	public string ClientRoot { get; set; }

	public int ChangeNum { get; set; }

	public int Timestamp { get; set; }

	public IEditorSaviorSyncDataT()
	{
		Type = EP4SyncMethodType.EditorSavior;
		ClientName = null;
		ClientRoot = null;
		ChangeNum = 0;
		Timestamp = 0;
	}
}
