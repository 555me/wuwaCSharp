using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RhythmJudgementPb
{
	[OriginalName("Perfect")]
	Perfect,
	[OriginalName("Great")]
	Great,
	[OriginalName("Good")]
	Good,
	[OriginalName("Bad")]
	Bad,
	[OriginalName("Miss")]
	Miss
}
