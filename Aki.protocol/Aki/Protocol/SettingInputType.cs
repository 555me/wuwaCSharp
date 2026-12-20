using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SettingInputType
{
	[OriginalName("Normal")]
	Normal,
	[OriginalName("Motorcycle")]
	Motorcycle,
	[OriginalName("MeleeMecha")]
	MeleeMecha,
	[OriginalName("RemoteMecha")]
	RemoteMecha
}
