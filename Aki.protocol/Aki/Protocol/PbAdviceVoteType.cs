using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PbAdviceVoteType
{
	[OriginalName("Up")]
	Up,
	[OriginalName("Cancel")]
	Cancel
}
