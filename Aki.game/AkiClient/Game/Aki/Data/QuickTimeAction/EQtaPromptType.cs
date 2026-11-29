using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.QuickTimeAction;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/EQtaPromptType.EQtaPromptType")]
public enum EQtaPromptType : byte
{
	Qta开始,
	进入有效范围提示,
	离开有效范围提示,
	按下提示,
	抬起提示,
	操作有效提示,
	操作无效提示,
	结果成功提示,
	结果失败提示,
	EQtaPromptType_MAX
}
