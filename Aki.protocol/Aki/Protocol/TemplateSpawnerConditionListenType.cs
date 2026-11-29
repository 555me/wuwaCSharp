using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum TemplateSpawnerConditionListenType
{
	[OriginalName("Create")]
	Create,
	[OriginalName("Clear")]
	Clear
}
