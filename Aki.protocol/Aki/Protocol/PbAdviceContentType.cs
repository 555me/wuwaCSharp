using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PbAdviceContentType
{
	[OriginalName("Sentence")]
	Sentence,
	[OriginalName("Conjunction")]
	Conjunction,
	[OriginalName("Expression")]
	Expression,
	[OriginalName("Motion")]
	Motion
}
