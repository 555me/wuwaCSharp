public class LevelInfo : ILevelInfo
{
	public int PreUpgradeLv { get; set; }

	public int UpgradeLv { get; set; }

	public string? FormatStringId { get; set; }

	public bool? IsMaxLevel { get; set; }
}
