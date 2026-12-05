using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum ETuningStandBubbleTriggerType
{
	Enter,
	StartLink,
	InvalidLink,
	LinkUp,
	LinkMiss,
	LinkComplete,
	Reset,
	TooLong
}
