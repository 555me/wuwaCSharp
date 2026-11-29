using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.NPC.SimpleNpcFlow;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/NPC/SimpleNpcFlow/ESimpleNpcFlowCheckType.ESimpleNpcFlowCheckType")]
public enum ESimpleNpcFlowCheckType : byte
{
	无,
	下雨,
	打雷,
	清晨,
	上午,
	下午,
	晚上,
	任务进行中,
	任务完成,
	上线第一次靠近,
	ESimpleNpcFlowCheckType_MAX
}
