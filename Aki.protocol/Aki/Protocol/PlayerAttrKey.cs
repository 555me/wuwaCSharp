using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PlayerAttrKey
{
	[OriginalName("Level")]
	Level,
	[OriginalName("Exp")]
	Exp,
	[OriginalName("Coin")]
	Coin,
	[OriginalName("RareCoin")]
	RareCoin,
	[OriginalName("HeadPhoto")]
	HeadPhoto,
	[OriginalName("HeadFrame")]
	HeadFrame,
	[OriginalName("AreaId")]
	AreaId,
	[OriginalName("Name")]
	Name,
	[OriginalName("Sign")]
	Sign,
	[OriginalName("Sex")]
	Sex,
	[OriginalName("OriginWorldLevel")]
	OriginWorldLevel,
	[OriginalName("CurWorldLevel")]
	CurWorldLevel,
	[OriginalName("WorldLevelTimeStamp")]
	WorldLevelTimeStamp,
	[OriginalName("CashCoin")]
	CashCoin,
	[OriginalName("WorldPermission")]
	WorldPermission,
	[OriginalName("PlayerTitle")]
	PlayerTitle
}
