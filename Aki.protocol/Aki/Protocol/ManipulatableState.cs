using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ManipulatableState
{
	[OriginalName("ManipulatableStateNone")]
	None,
	[OriginalName("ManipulatableStateReset")]
	Reset,
	[OriginalName("ManipulatableStateBeChanting")]
	BeChanting,
	[OriginalName("ManipulatableStateBeDrawing")]
	BeDrawing,
	[OriginalName("ManipulatableStateBeHolding")]
	BeHolding,
	[OriginalName("ManipulatableStateBePrecasting")]
	BePrecasting,
	[OriginalName("ManipulatableStateBeCastingToTarget")]
	BeCastingToTarget,
	[OriginalName("ManipulatableStateBeCastingToOutlet")]
	BeCastingToOutlet,
	[OriginalName("ManipulatableStateBeCastingProjectile")]
	BeCastingProjectile,
	[OriginalName("ManipulatableStateBeCastingFree")]
	BeCastingFree,
	[OriginalName("ManipulatableStateMatchingOutlet")]
	MatchingOutlet,
	[OriginalName("ManipulatableStateBeDropping")]
	BeDropping,
	[OriginalName("ManipulatableStateBeAdsorbed")]
	BeAdsorbed
}
