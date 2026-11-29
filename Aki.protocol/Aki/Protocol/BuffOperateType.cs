using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BuffOperateType
{
	[OriginalName("AddBuff")]
	AddBuff,
	[OriginalName("RemoveBuff")]
	RemoveBuff,
	[OriginalName("UndoBuff")]
	UndoBuff
}
