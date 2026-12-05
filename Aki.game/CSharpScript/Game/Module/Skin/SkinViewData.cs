using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Skin;

public class SkinViewData : ISkinViewData
{
	public int RoleId { get; set; }

	public int WeaponId { get; set; }

	public EUiTabViewName TabViewName { get; set; }

	public bool NeedLoadRole { get; set; }

	public int? FlySkinId { get; set; }

	public EFlySkinTab? FlySkinTab { get; set; }

	public int? CalabashSkinId { get; set; }

	public int? SelectRoleSkinId { get; set; }

	public int? OrnamentSkinId { get; set; }

	public int? OrnamentId { get; set; }

	public bool? SkipOrnamentCameraBlend { get; set; }
}
