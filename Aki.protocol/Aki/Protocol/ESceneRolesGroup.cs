using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ESceneRolesGroup
{
	[OriginalName("GroupNone")]
	GroupNone,
	[OriginalName("Battle")]
	Battle,
	[OriginalName("Phantom")]
	Phantom,
	[OriginalName("Plot")]
	Plot,
	[OriginalName("Moto")]
	Moto,
	[OriginalName("PianoPlaying")]
	PianoPlaying,
	[OriginalName("SelfPortrait")]
	SelfPortrait,
	[OriginalName("RoleGroupMax")]
	RoleGroupMax
}
