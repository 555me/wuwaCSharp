namespace CSharpScript.Launcher;

public class StorageAlertLog : HotPatchLogData
{
	public int i_remaining_space;

	public StorageAlertLog(int remainingSpace, string? uniqueId = null, string? playerId = null)
		: base("1711", uniqueId, playerId)
	{
		i_remaining_space = remainingSpace;
	}
}
