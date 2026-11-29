using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum IllustratedType
{
	[OriginalName("Monster")]
	Monster,
	[OriginalName("VocalCorpse")]
	VocalCorpse,
	[OriginalName("ViewPoint")]
	ViewPoint,
	[OriginalName("Weapon")]
	Weapon,
	[OriginalName("Animal")]
	Animal,
	[OriginalName("Item")]
	Item,
	[OriginalName("Chip")]
	Chip,
	[OriginalName("Photograph")]
	Photograph,
	[OriginalName("Noun")]
	Noun
}
