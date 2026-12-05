public class SpecialSkillRebecca : SpecialSkillAimingBase
{
	private const long REBECCA_AIM_MARK_CUE_ID = 1308503001L;

	private CharacterSkillComponent? SkillComp;

	private readonly int HalfWidth = 750;

	private readonly int HalfHeight = 400;

	private BaseLockOnComponent? LockOnComp;

	private int AimMarkCueHandle;

	private GameplayCueEffect? AimMarkCue;

	private CharacterGameplayCueComponent? TargetCueComp;

	protected override int AimingTagId => GameplayTagDefine.EGameplayTagId["角色.Common.瞄准镜头.Rebecca瞄准"];

	protected override EEventName SwitchLockTargetEventName => EEventName.SpecialSkillRebeccaSwitchLockTarget;

	public SpecialSkillRebecca(CharacterSpecialSkillComponent specialSkillComponent)
		: base(specialSkillComponent)
	{
	}

	public override void OnStart()
	{
		SkillComp = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<CharacterSkillComponent>();
		LockOnComp = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<BaseLockOnComponent>();
		base.OnStart();
	}

	protected override void OnAimingStart()
	{
		if (SkillComp != null)
		{
			SkillComp.SkillTarget = null;
			SkillComp.SkillTargetSocket = "";
		}
		LockOn();
	}

	protected override void LockOn()
	{
		LockOnRect(Distance, HalfWidth, HalfHeight);
	}

	protected override void DoOnTargetLocked(EntityHandle target, string socketName)
	{
		LockOnComp?.LockOnSpecifyTarget(target, socketName);
		if (SkillComp != null && LockOnComp != null)
		{
			SkillComp.SkillTarget = LockOnComp.GetCurrentTarget();
			SkillComp.SkillTargetSocket = LockOnComp.GetCurrentTargetSocketName();
		}
		AddAimMarkCue(target, socketName);
	}

	protected override void DoOnTargetUnlocked(EntityHandle target, string socketName)
	{
		LockOnComp?.LockOnSpecifyTarget(null);
		if (SkillComp != null)
		{
			SkillComp.SkillTarget = null;
			SkillComp.SkillTargetSocket = "";
		}
		RemoveAimMarkCue();
	}

	private void AddAimMarkCue(EntityHandle target, string socketName)
	{
		RemoveAimMarkCue();
		WorldEntity? entity = target.Entity;
		CharacterGameplayCueComponent characterGameplayCueComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterGameplayCueComponent>() : null);
		if (characterGameplayCueComponent == null)
		{
			return;
		}
		TargetCueComp = characterGameplayCueComponent;
		AimMarkCueHandle = characterGameplayCueComponent.AddCue(1308503001L);
		if (AimMarkCueHandle != 0)
		{
			AimMarkCue = characterGameplayCueComponent.GetCueByHandle(AimMarkCueHandle) as GameplayCueEffect;
			if (AimMarkCue != null && !string.IsNullOrEmpty(socketName))
			{
				AimMarkCue.SetSocketAndReattach(socketName);
			}
		}
	}

	private void RemoveAimMarkCue()
	{
		if (TargetCueComp != null && AimMarkCueHandle != 0)
		{
			TargetCueComp.RemoveCueByHandle(AimMarkCueHandle);
		}
		AimMarkCueHandle = 0;
		AimMarkCue = null;
		TargetCueComp = null;
	}
}
