using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum ETalkOptionPreConditionType
{
	PreOption,
	Condition,
	[EnumStringMember("FirstAppear")]
	FirstSelect,
	SystemCondition
}
