using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EDamageImmune
{
	[OriginalName("EDamageImmune_Default")]
	Default,
	[OriginalName("EDamageImmune_Invincible")]
	Invincible,
	[OriginalName("EDamageImmune_BuffEffectElement")]
	BuffEffectElement,
	[OriginalName("EDamageImmune_BulletCurNoCtrl")]
	BulletCurNoCtrl,
	[OriginalName("EDamageImmune_VehiclePassenger")]
	VehiclePassenger,
	[OriginalName("EDamageImmune_FishBoat")]
	FishBoat,
	[OriginalName("EDamageImmune_Revive")]
	Revive
}
