using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESkillTargetDirection.ESkillTargetDirection")]
public enum ESkillTargetDirection : byte
{
	技能目标方向,
	摇杆方向,
	角色方向,
	相机方向,
	技能目标方向_载具专用_,
	相机方向_水平_垂直_,
	ESkillTargetDirection_MAX
}
