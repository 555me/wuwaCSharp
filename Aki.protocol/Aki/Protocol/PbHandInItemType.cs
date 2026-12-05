using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PbHandInItemType
{
	[OriginalName("ItemIds")]
	ItemIds,
	[OriginalName("ItemType")]
	ItemType
}
