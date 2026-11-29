using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/MaterialContainer/ECharacterBodySpecifiedType.ECharacterBodySpecifiedType")]
public enum ECharacterBodySpecifiedType : byte
{
	All,
	Body,
	Weapon,
	Hulu,
	WeaponAndHulu,
	Other,
	ExtraBody,
	External,
	ECharacterBodySpecifiedType_MAX
}
