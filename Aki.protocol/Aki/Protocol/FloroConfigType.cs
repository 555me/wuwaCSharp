using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FloroConfigType
{
	[OriginalName("FloroCard")]
	FloroCard,
	[OriginalName("FloroRace")]
	FloroRace,
	[OriginalName("FloroTask")]
	FloroTask,
	[OriginalName("FloroSkill")]
	FloroSkill,
	[OriginalName("FloroToy")]
	FloroToy,
	[OriginalName("FloroIns")]
	FloroIns,
	[OriginalName("FloroSubIns")]
	FloroSubIns,
	[OriginalName("SubInsHistory")]
	SubInsHistory
}
