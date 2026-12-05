using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.WuwaGo;

[EnumExtensions]
public enum EGameplayEntityState
{
	[EnumStringMember("关卡.Common.状态.封锁")]
	Locked,
	[EnumStringMember("关卡.Common.状态.常态")]
	Normal,
	[EnumStringMember("关卡.Common.状态.激活")]
	Activated,
	[EnumStringMember("关卡.Common.状态.完成")]
	Completed
}
