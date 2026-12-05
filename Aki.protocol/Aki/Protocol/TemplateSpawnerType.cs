using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum TemplateSpawnerType
{
	[OriginalName("TemplateDefault")]
	TemplateDefault,
	[OriginalName("TemplateMatrix")]
	TemplateMatrix
}
