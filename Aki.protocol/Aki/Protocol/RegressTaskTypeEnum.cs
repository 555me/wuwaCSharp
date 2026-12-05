using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RegressTaskTypeEnum
{
	[OriginalName("TaskReward")]
	TaskReward,
	[OriginalName("Questionnaire")]
	Questionnaire,
	[OriginalName("SignReward")]
	SignReward
}
