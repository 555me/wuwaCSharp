namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public interface ISolarSpeedRolePanelData
{
	int Rank { get; set; }

	int PlayerId { get; set; }

	bool IsAddButtonAvailable { get; set; }

	bool IsSelf { get; set; }

	string BgPath { get; set; }

	string? MedalTexturePath { get; set; }

	string MedalColorHex { get; set; }

	string FxColorHex { get; set; }

	string? PlayerIndexIconPath { get; set; }

	string NameText { get; set; }

	string? DescTextId { get; set; }

	string? TitleTextId { get; set; }

	ISolarSpeedRoleIconPanelData IconData { get; set; }

	string? AvatarTexturePath { get; set; }

	string? LineTexturePath { get; set; }

	string? BgTexturePath { get; set; }
}
