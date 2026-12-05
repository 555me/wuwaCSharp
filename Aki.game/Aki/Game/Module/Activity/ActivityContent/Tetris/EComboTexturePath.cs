using CSharpScript.Core.Common;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

[EnumExtensions]
public enum EComboTexturePath
{
	[EnumStringMember("/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGood.T_FloatGood")]
	Good,
	[EnumStringMember("/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGreat.T_FloatGreat")]
	Great,
	[EnumStringMember("/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatExcellent.T_FloatExcellent")]
	Excellent,
	[EnumStringMember("/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatUnbelievable.T_FloatUnbelievable")]
	Unbelievable,
	[EnumStringMember("/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatCombo.T_FloatCombo")]
	Combo
}
