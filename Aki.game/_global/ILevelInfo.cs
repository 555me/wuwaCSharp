public interface ILevelInfo
{
	int PreUpgradeLv { get; set; }

	int UpgradeLv { get; set; }

	string? FormatStringId { get; set; }

	bool? IsMaxLevel { get; set; }
}
