using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Role.Common.Data.Enum;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/Role/Common/Data/Enum/EPerformanceRoleState.EPerformanceRoleState")]
public enum EPerformanceRoleState : byte
{
	None,
	Attribute,
	Attribute_Inten,
	Attribute_Perform,
	Skill_Head,
	Skill,
	Weapon,
	Resonance,
	Chip,
	CreateRole_Forward,
	CreateRole_Back,
	CreateRole_Idle,
	RoleBreach,
	Favor,
	Favor_Experience,
	Favor_Voice,
	Favor_Action,
	CreateRole_Head,
	CreateRole_Login,
	RoleElement,
	RoleElement_Stand,
	RoleElement_End,
	EPerformanceRoleState_MAX
}
