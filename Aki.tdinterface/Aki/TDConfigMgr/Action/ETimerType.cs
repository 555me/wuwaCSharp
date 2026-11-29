using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum ETimerType
{
	CountDownChallenge,
	[EnumStringMember("GameStartCountDown")]
	PlayStartCountDown,
	PublicTime,
	WaitTime,
	BehaviorTreeTimer1,
	BehaviorTreeTimer2,
	BehaviorTreeTimer3,
	BehaviorTreeTimer4,
	BehaviorTreeTimer5
}
