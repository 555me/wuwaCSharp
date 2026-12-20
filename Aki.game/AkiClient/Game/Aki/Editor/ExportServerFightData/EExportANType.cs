using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/EExportANType.EExportANType")]
public enum EExportANType : byte
{
	Default,
	AN_ReSkillEvent,
	AN_SkillEvent_HoldShot,
	AN_TsAnimNotifyAddBuff,
	AN_AddBuffByBlackboard,
	ANS_TsAnimNotifyStateAddBuff,
	ANS_CounterAttack,
	ANS_SkillEvent,
	ANS_BulletDuration,
	AN_TsAnimNotifyReSkillEvent,
	ANS_VisionCounterAttack,
	AN_TsAnimNotifySkillBehavior,
	ANS_CaughtBinding,
	AN_ChangeRoleQte,
	ANS_CaughtTrigger,
	ANS_MontageSpeedChange,
	ANS_Attach,
	AN_Detach,
	AN_JoinTeamQte,
	AN_AddTag,
	ANS_AddTag,
	AN_BattleQte,
	ANS_TsAnimNotifySkillBehavior,
	ANS_TsAnimNotifyStateConcomitantInherit,
	ANS_BattleQte,
	AN_TsAnimNotifyBulletPattern,
	ANS_TsAnimNotifyBulletPattern,
	ANS_QuickTimeAction,
	AN_TsAnimNotifyOpenQuickHack,
	AN_QuickTimeAction,
	AN_TsAnimNotifyRemoveBuff,
	AN_TsAnimNotifyTeamCoopBullet,
	AN_TsAnimNotifyAddHookBuff,
	EExportANType_MAX
}
