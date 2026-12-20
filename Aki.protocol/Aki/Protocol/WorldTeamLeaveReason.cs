using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum WorldTeamLeaveReason
{
	[OriginalName("Initiative")]
	Initiative,
	[OriginalName("BeKick")]
	BeKick,
	[OriginalName("Dissolve")]
	Dissolve,
	[OriginalName("Logout")]
	Logout,
	[OriginalName("ToOwnBigWorld")]
	ToOwnBigWorld,
	[OriginalName("PSNAccountLogin")]
	PsnaccountLogin,
	[OriginalName("CheckClientVersionFailed")]
	CheckClientVersionFailed,
	[OriginalName("SceneBlockSplitFail")]
	SceneBlockSplitFail,
	[OriginalName("XboxaccountLogin")]
	XboxaccountLogin,
	[OriginalName("InstPlayEnd")]
	InstPlayEnd,
	[OriginalName("KickOutOnSettleReLogin")]
	KickOutOnSettleReLogin
}
