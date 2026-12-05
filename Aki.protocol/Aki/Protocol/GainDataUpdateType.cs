using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum GainDataUpdateType
{
	[OriginalName("GainDataAdd")]
	GainDataAdd,
	[OriginalName("GainDataDelete")]
	GainDataDelete,
	[OriginalName("GainDataUpdate")]
	GainDataUpdate
}
