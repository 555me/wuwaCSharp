using CSharpScript.Core.Common;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

[EnumExtensions]
public enum EComboBgTexturePath
{
	[EnumStringMember("/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGoodBg.T_FloatGoodBg")]
	Good,
	[EnumStringMember("/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGreatBg.T_FloatGreatBg")]
	Great,
	[EnumStringMember("/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatExcellentBg.T_FloatExcellentBg")]
	Excellent,
	[EnumStringMember("/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatUnbelievableBg.T_FloatUnbelievableBg")]
	Unbelievable,
	[EnumStringMember("/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatComboBg.T_FloatComboBg")]
	Combo,
	[EnumStringMember("/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatDefaultBg.T_FloatDefaultBg")]
	Default
}
