using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Plot;

[EnumExtensions]
public enum EPlotLevel
{
	[EnumStringMember("LevelA")]
	LevelA,
	[EnumStringMember("LevelB")]
	LevelB,
	[EnumStringMember("LevelC")]
	LevelC,
	[EnumStringMember("LevelD")]
	LevelD,
	[EnumStringMember("LevelE")]
	LevelE,
	[EnumStringMember("Prompt")]
	Prompt,
	[EnumStringMember("ControlEntity")]
	ControlEntity
}
