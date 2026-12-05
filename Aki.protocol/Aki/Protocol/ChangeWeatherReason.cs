using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ChangeWeatherReason
{
	[OriginalName("ClientDefault")]
	ClientDefault,
	[OriginalName("ClientSkill")]
	ClientSkill
}
