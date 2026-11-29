using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESkillTargetPriority.ESkillTargetPriority")]
public enum ESkillTargetPriority : byte
{
	摇杆方向优先,
	角色方向优先,
	锁定目标优先,
	距离优先,
	镜头方向优先,
	摇杆方向优先_精准模式_,
	镜头方向优先_精准模式_,
	角色方向优先_精准模式_,
	系统设置,
	ESkillTargetPriority_MAX
}
