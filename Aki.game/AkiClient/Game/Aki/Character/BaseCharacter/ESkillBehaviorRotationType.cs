using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESkillBehaviorRotationType.ESkillBehaviorRotationType")]
public enum ESkillBehaviorRotationType : byte
{
	技能目标,
	小队当前角色,
	召唤者_伴生物专用_,
	当前小队摄像机_玩家专用_,
	技能目标玩家摄像机_怪物专用_,
	技能施法者朝向,
	输入朝向_玩家专用_,
	ESkillBehaviorRotationType_MAX
}
