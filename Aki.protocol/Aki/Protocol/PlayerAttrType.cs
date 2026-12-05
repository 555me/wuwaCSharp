using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PlayerAttrType
{
	[OriginalName("Int32")]
	Int32,
	[OriginalName("String")]
	String
}
