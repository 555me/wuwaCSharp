using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ClientDeviceLevel
{
	[OriginalName("Low")]
	Low,
	[OriginalName("Medium")]
	Medium,
	[OriginalName("High")]
	High
}
