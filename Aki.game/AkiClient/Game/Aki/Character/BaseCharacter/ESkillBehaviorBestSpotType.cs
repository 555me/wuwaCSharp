using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESkillBehaviorBestSpotType.ESkillBehaviorBestSpotType")]
public enum ESkillBehaviorBestSpotType : byte
{
	撞墙停止,
	撞墙停止_技能施法者不穿墙,
	四向查询,
	四向查询_技能施法者不穿墙,
	四向查询_前台角色不穿墙_QTE专用_,
	编队位置,
	ESkillBehaviorBestSpotType_MAX
}
