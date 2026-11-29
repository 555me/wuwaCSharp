using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PhantomSettingType
{
	[OriginalName("AutoLock")]
	AutoLock,
	[OriginalName("AutoDisuse")]
	AutoDisuse
}
