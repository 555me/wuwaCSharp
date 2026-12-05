using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

[JsonConverter(typeof(EDropCatchCommandNameJsonConverter))]
[EnumExtensions]
public enum EDropCatchCommandName
{
	[EnumStringMember("SpawnDropItem")]
	SpawnDropItem,
	[EnumStringMember("AddEnergy")]
	AddEnergy,
	[EnumStringMember("FullEnergy")]
	FullEnergy,
	[EnumStringMember("AddScore")]
	AddScore,
	[EnumStringMember("AddTime")]
	AddTime,
	[EnumStringMember("MoveRole")]
	MoveRole,
	[EnumStringMember("CrazyMode")]
	CrazyMode,
	[EnumStringMember("AddShield")]
	AddShield,
	[EnumStringMember("ConvertDropItem")]
	ConvertDropItem,
	[EnumStringMember("ModifyRoleSpeed")]
	ModifyRoleSpeed,
	[EnumStringMember("ModifyDropPoolTimeInterval")]
	ModifyDropPoolTimeInterval,
	[EnumStringMember("ModifyAddScoreRate")]
	ModifyAddScoreRate,
	[EnumStringMember("ModifyEnergyGetRate")]
	ModifyEnergyGetRate,
	[EnumStringMember("ShowLeftMsg")]
	ShowLeftMsg,
	[EnumStringMember("ShowFloatEff")]
	ShowFloatEff,
	[EnumStringMember("ChangeRoleColor")]
	ChangeRoleColor,
	[EnumStringMember("PostAudioEvent")]
	PostAudioEvent,
	[EnumStringMember("PlayFlow")]
	PlayFlow,
	[EnumStringMember("SetInputEnabled")]
	SetInputEnabled
}
