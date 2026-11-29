using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.QuickTimeAction.Customization;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/Customization/EQtaCustomization_ProgressResetType.EQtaCustomization_ProgressResetType")]
public enum EQtaCustomization_ProgressResetType : byte
{
	停止,
	重置,
	倒转,
	结束,
	EQtaCustomization_MAX
}
