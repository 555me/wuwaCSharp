using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.UI;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Fight/UI/EPanelQteCustomAction.EPanelQteCustomAction")]
public enum EPanelQteCustomAction : byte
{
	RemoveFrozenBuff,
	ChangeRole,
	FreeRunningRush,
	FreeRunningHook,
	FreeRunningJump,
	EPanelQteCustomAction_MAX
}
