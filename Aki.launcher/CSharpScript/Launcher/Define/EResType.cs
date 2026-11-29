using CSharpScript.Core.Common;

namespace CSharpScript.Launcher.Define;

[EnumExtensions]
public enum EResType
{
	Launcher,
	Resource,
	Shader,
	Lang,
	Video,
	[EnumStringMember("Option")]
	Optional
}
