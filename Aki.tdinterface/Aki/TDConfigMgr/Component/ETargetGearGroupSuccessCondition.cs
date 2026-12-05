using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Component;

[EnumExtensions]
public enum ETargetGearGroupSuccessCondition
{
	SameSpecificState,
	SameArbitraryState,
	CountDownState,
	SpecificTargetState
}
