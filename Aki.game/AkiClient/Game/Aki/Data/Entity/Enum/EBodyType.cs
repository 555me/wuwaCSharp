using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Entity.Enum;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Entity/Enum/EBodyType.EBodyType")]
public enum EBodyType : byte
{
	None,
	MaleS,
	MaleM,
	MaleXL,
	FemaleS,
	FemaleMS,
	FemaleM,
	FemaleXL,
	ShopHand,
	ShopStore,
	ShopDoll,
	ShopPhonograph,
	ShopPicture,
	EBodyType_MAX
}
