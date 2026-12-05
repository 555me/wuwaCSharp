using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum ESetBattleTagType
{
	[EnumStringMember("怪物.common.关卡.通信专用.幻象落地开启")]
	BattleMonsterLanding,
	[EnumStringMember("怪物.common.关卡.通信专用.唤醒者")]
	BattleFinalMonsterLanding,
	[EnumStringMember("怪物.common.关卡.睡觉")]
	BattleMonsterSleep
}
