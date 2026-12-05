using CSharpScript.Core.Common;

namespace CSharpScript.Launcher.Define;

[EnumExtensions]
public enum EResFile
{
	[EnumStringMember(".pak")]
	PAK,
	[EnumStringMember(".sig")]
	SIG,
	[EnumStringMember(".utoc")]
	UTOC,
	[EnumStringMember(".ucas")]
	UCAS
}
