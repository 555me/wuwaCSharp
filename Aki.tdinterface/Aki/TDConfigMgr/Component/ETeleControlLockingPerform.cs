using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Component;

[EnumExtensions]
public enum ETeleControlLockingPerform
{
	[EnumStringMember("关卡.Common.表现.被控物.匹配正确")]
	RightMatch,
	[EnumStringMember("关卡.Common.表现.被控物.匹配错误")]
	WrongMatch
}
