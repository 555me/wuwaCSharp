using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ChatContentType
{
	[OriginalName("Text")]
	Text,
	[OriginalName("Emoji")]
	Emoji
}
