using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

[EnumExtensions]
public enum EDropCatchResourceId
{
	[EnumStringMember("UiItem_GoldCatchPnlDropItem")]
	DropItem,
	[EnumStringMember("UiItem_GoldCatchPnlRole")]
	Role,
	[EnumStringMember("UiItem_GoldCatchPnlRoleBuff")]
	RoleBuff,
	[EnumStringMember("UiItem_GoldCatchCountdown")]
	CountDown,
	[EnumStringMember("UiItem_RoleFx")]
	RoleFx,
	[EnumStringMember("UiItem_DropItemFx")]
	DropItemFx
}
