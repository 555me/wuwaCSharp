using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.QuickTimeAction;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/EQtaResultType.EQtaResultType")]
public enum EQtaResultType : byte
{
	None,
	成功,
	失败,
	超时,
	失活,
	EQtaResultType_MAX
}
