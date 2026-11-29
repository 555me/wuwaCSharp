namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolEndingSnapshotRoleEntry
{
	public bool IsUnlocked { get; }

	public int FavorLevel { get; }

	public bool IsFavorValueFull { get; }

	public int GiftReceivedCount { get; }

	public SolarSchoolEndingSnapshotRoleEntry(SolarSchoolRoleData role)
	{
		IsUnlocked = role.IsUnlocked;
		FavorLevel = role.FavorLevel;
		IsFavorValueFull = role.IsFavorValueFull();
		GiftReceivedCount = role.GiftReceivedCount;
	}
}
