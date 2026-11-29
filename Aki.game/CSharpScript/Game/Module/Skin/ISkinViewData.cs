using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Skin;

public interface ISkinViewData
{
	int RoleId { get; set; }

	int WeaponId { get; set; }

	EUiTabViewName TabViewName { get; set; }

	bool NeedLoadRole { get; set; }

	int? FlySkinId { get; set; }

	EFlySkinTab? FlySkinTab { get; set; }

	int? CalabashSkinId { get; set; }

	int? SelectRoleSkinId { get; set; }

	int? OrnamentSkinId { get; set; }

	int? OrnamentId { get; set; }

	bool? SkipOrnamentCameraBlend { get; set; }
}
