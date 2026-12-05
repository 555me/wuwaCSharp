using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EMoveEvent
{
	[EnumStringMember("怪物.common.关卡.朝目标点移动.走")]
	Walk,
	[EnumStringMember("怪物.common.关卡.朝目标点移动.跑")]
	Run
}
