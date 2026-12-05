using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EPlotMode
{
	[EnumStringMember("LevelA")]
	LevelA,
	[EnumStringMember("LevelB")]
	LevelB,
	[EnumStringMember("LevelC")]
	LevelC,
	[EnumStringMember("LevelD")]
	LevelD,
	[EnumStringMember("Prompt")]
	Prompt,
	[EnumStringMember("Reigns")]
	Reigns,
	[EnumStringMember("PhoneMessage")]
	PhoneMessage,
	[EnumStringMember("Avg")]
	Avg,
	[EnumStringMember("ControlEntity")]
	ControlEntity
}
