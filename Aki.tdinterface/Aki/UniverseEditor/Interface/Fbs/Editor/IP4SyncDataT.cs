namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IP4SyncDataT
{
	public EP4SyncMethodType Type { get; set; }

	public IP4SyncDataT()
	{
		Type = EP4SyncMethodType.EditorSavior;
	}
}
