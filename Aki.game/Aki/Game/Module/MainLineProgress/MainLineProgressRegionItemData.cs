namespace Aki.Game.Module.MainLineProgress;

public class MainLineProgressRegionItemData
{
	public int RegionId;

	public string? RegionName;

	public string CrystalIconNorPath = string.Empty;

	public string CrystalIconFinishPath = string.Empty;

	public string BadgeIconPath = string.Empty;

	public int Progress;

	public int Total;

	public bool IsContinuing;

	public bool IsAllFinished;
}
