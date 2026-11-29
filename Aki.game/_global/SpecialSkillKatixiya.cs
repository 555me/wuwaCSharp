using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class SpecialSkillKatixiya : SpecialSkillMorphBase
{
	private const int UPDATE_MATERIAL_DELAY = 500;

	private RoleEnergyComponent? RoleEnergyComp;

	private TimerHandle? UpdateMaterialTimer;

	protected override string MorphBuffsConfigKey => "KatixiyaMorphBuffs";

	protected override string MorphCueIdConfigKey => "KatixiyaMorphCues";

	protected override string ResetMorphSkillsConfigKey => "KatixiyaResetMorphSkills";

	protected override string NotResetMorphSkillsConfigKey => "KatixiyaNotResetMorphSkills";

	protected override string ChangeRoleResetMorphTagsConfigKey => "KatixiyaChangeRoleResetMorphTags";

	protected override string GetSubMeshConfigKey(EMorphType morphType)
	{
		return morphType switch
		{
			EMorphType.默认形态 => "KatixiyaMorph0SubMeshList", 
			EMorphType.变身形态 => "KatixiyaMorph1SubMeshList", 
			_ => "", 
		};
	}

	public SpecialSkillKatixiya(CharacterSpecialSkillComponent specialSkillComponent)
		: base(specialSkillComponent)
	{
	}

	public override void OnStart()
	{
		base.OnStart();
		Entity entity = ((EntityComponent)SpecialSkillComponent).Entity;
		RoleEnergyComp = entity.GetComponent<RoleEnergyComponent>();
		EventSystem.Instance.AddWithTarget<Entity, EMorphType, EMorphType>(entity, EEventName.OnBeforeCharacterMorphTypeChanged, OnBeforeCharacterMorphTypeChanged);
	}

	public override void OnEnd()
	{
		base.OnEnd();
		Entity entity = ((EntityComponent)SpecialSkillComponent).Entity;
		EventSystem.Instance.RemoveWithTarget<Entity, EMorphType, EMorphType>(entity, EEventName.OnBeforeCharacterMorphTypeChanged, OnBeforeCharacterMorphTypeChanged);
		ClearTimer();
	}

	private void ClearTimer()
	{
		if (UpdateMaterialTimer != null)
		{
			TimerSystem.Instance.Remove(UpdateMaterialTimer);
			UpdateMaterialTimer = null;
		}
	}

	private void CheckCurrentSkill()
	{
		Skill skill = SkillComp?.CurrentSkill;
		if (skill == null)
		{
			return;
		}
		UAnimMontage[] loadedMontages = skill.GetLoadedMontages();
		if (loadedMontages == null)
		{
			return;
		}
		UAnimInstance val = AnimComp?.MainAnimInstance;
		if (val == null)
		{
			return;
		}
		UAnimMontage[] array = loadedMontages;
		foreach (UAnimMontage val2 in array)
		{
			if (val.Montage_IsPlaying(val2))
			{
				SkillComp?.StopGroup1Skill("形态变化时存在正在播放的技能动画");
				break;
			}
		}
	}

	protected override void OnCharacterMorphTypeChanged(Entity entity, EMorphType newMorphType, EMorphType oldMorphType)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		if (newMorphType == EMorphType.默认形态)
		{
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp != null && actorComp.IsRoleAndCtrlByMe)
			{
				ClearTimer();
				UpdateMaterialTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					RoleEnergyComp?.RefreshStarScarMaterial();
					UpdateMaterialTimer = null;
				}), 500f, (Stat)null, (string)null, true, 1f);
			}
		}
		RefreshNoUpdateMeshes(newMorphType);
	}

	private void OnBeforeCharacterMorphTypeChanged(Entity entity, EMorphType newMorphType, EMorphType oldMorphType)
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsRoleAndCtrlByMe)
		{
			CheckCurrentSkill();
			CharacterDitherEffectController ditherEffectController = ActorComp.Actor.DitherEffectController;
			if (ditherEffectController == null || ditherEffectController.CurrentDitherValue != 1.0)
			{
				ActorComp.Actor.CharRenderingComponent?.SetDitherEffect(1f, ECharacterDitherType.Fight);
			}
		}
	}
}
