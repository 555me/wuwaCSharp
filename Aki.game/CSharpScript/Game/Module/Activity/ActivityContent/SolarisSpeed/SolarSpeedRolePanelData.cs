namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class SolarSpeedRolePanelData : ISolarSpeedRolePanelData
{
	public int Rank { get; set; }

	public int PlayerId { get; set; }

	public bool IsAddButtonAvailable { get; set; }

	public bool IsSelf { get; set; }

	public string BgPath { get; set; }

	public string? MedalTexturePath { get; set; }

	public string MedalColorHex { get; set; }

	public string FxColorHex { get; set; }

	public string? PlayerIndexIconPath { get; set; }

	public string NameText { get; set; }

	public string? DescTextId { get; set; }

	public string? TitleTextId { get; set; }

	public ISolarSpeedRoleIconPanelData IconData { get; set; }

	public string? AvatarTexturePath { get; set; }

	public string? LineTexturePath { get; set; }

	public string? BgTexturePath { get; set; }
}
