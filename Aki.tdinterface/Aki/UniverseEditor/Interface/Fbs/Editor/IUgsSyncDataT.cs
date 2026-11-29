namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IUgsSyncDataT
{
	public EP4SyncMethodType Type { get; set; }

	public string ClientName { get; set; }

	public string StreamName { get; set; }

	public int CurrentChangeNumber { get; set; }

	public string LastSyncTime { get; set; }

	public int Timestamp { get; set; }

	public IUgsSyncDataT()
	{
		Type = EP4SyncMethodType.EditorSavior;
		ClientName = null;
		StreamName = null;
		CurrentChangeNumber = 0;
		LastSyncTime = null;
		Timestamp = 0;
	}
}
