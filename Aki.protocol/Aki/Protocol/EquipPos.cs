using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EquipPos
{
	[OriginalName("Weapon")]
	Weapon,
	[OriginalName("WeaponSkin")]
	WeaponSkin,
	[OriginalName("End")]
	End
}
