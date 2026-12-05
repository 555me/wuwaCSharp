using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EPlayLevelSequenceType
{
	[EnumStringMember("direct")]
	Direct,
	[EnumStringMember("shortestPath")]
	ShortestPath,
	[EnumStringMember("loop")]
	Loop,
	[EnumStringMember("instant")]
	Instant
}
