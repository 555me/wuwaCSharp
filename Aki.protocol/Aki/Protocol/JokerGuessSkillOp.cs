using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum JokerGuessSkillOp
{
	[OriginalName("Use")]
	Use,
	[OriginalName("GiveUp")]
	GiveUp
}
