using UnrealEngine;

public class SpecialSkillLuPa : SpecialSkillAimingBase
{
	private const int SpecialSkillId = 1207601;

	private readonly int Radius = 500;

	private CharacterSkillComponent? SkillComp;

	private CreatureDataComponent? CreatureDataComp;

	private Skill? SpecialSkill;

	private long LockOnBuffId;

	protected override int AimingTagId => GameplayTagDefine.EGameplayTagId["角色.Common.瞄准镜头.露帕瞄准"];

	protected override EEventName SwitchLockTargetEventName => EEventName.SpecialSkillLuPaSwitchLockTarget;

	public SpecialSkillLuPa(CharacterSpecialSkillComponent specialSkillComponent)
		: base(specialSkillComponent)
	{
	}

	public override void OnStart()
	{
		SkillComp = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<CharacterSkillComponent>();
		CreatureDataComp = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<CreatureDataComponent>();
		SpecialSkill = SkillComp?.GetSkill(1207601);
		if (LockOnBuffId == 0L)
		{
			TArray<long> val = SpecialSkill?.SkillInfo?.SpecialBuffInCode;
			if (val != null && val.Num() > 0)
			{
				LockOnBuffId = val.Get(0);
			}
		}
		base.OnStart();
	}

	protected override void LockOn()
	{
		LockOnCircle(Distance, Radius);
	}

	protected override void DoOnTargetLocked(EntityHandle target, string socketName)
	{
		WorldEntity? entity = target.Entity;
		((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null)?.AddBuff(LockOnBuffId, new AddBuffParam
		{
			InstigatorId = CreatureDataComp.GetCreatureDataId(),
			Reason = "露帕特殊技能瞄准目标加Buff",
			PreMessageId = SpecialSkill?.CombatMessageId
		});
	}

	protected override void DoOnTargetUnlocked(EntityHandle target, string socketName)
	{
		if (target.Valid)
		{
			WorldEntity? entity = target.Entity;
			((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null)?.RemoveBuff(LockOnBuffId, -1, "露帕特殊技能瞄准目标移除Buff", SpecialSkill?.CombatMessageId);
		}
	}
}
