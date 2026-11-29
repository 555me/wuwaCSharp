using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnrealEngine;

public class CodeSkill_Feixue_Jvhe_Air : CodeSkillBase
{
	private const int JVHE_MONTAGE_INDEX = 0;

	private const int JVHE_SECOND_MONTAGE_INDEX = 1;

	private const string JVHE_STAGE_BLACKBOARD_KEY = "居合段数";

	private const string JVHE_BULLET_ID = "1108124001";

	private const string JVHE_NO_STACK_BULLET_ID = "1108124003";

	private const string GP_BULLET_NAME = "绯雪二形态-空中居合-GP子弹（无伤害）";

	private const string GP_PARRY_BULLET_NAME = "绯雪二形态-空中居合-GP拼刀子弹（无伤害）";

	private ITagTask? ParryWeakTask;

	private bool CanLand;

	private bool LandCheckDone;

	private bool MontageActive;

	private bool CanLandListenerActive;

	public CodeSkill_Feixue_Jvhe_Air(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnBegin(Skill skill)
	{
		ClearParryWeakTask();
		RemoveCanLandEventListener();
		CanLand = false;
		LandCheckDone = false;
		MontageActive = false;
		ApplyStartBranch(skill);
		if (GetJvheStage() == 0)
		{
			PlayJvheMontage(skill, 0, 1);
		}
		else
		{
			PlayJvheMontage(skill, 1, 0);
		}
	}

	public override void OnTick(float delta, Skill skill)
	{
		if (!MontageActive || !CanLand || LandCheckDone)
		{
			return;
		}
		BaseTagComponent component = Entity.GetComponent<BaseTagComponent>();
		if (component != null && !component.HasAllTag(new int[2]
		{
			GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"],
			GameplayTagDefine.EGameplayTagId["行为状态.动作状态.其他"]
		}))
		{
			LandCheckDone = true;
			if (component.HasAnyTag((IEnumerable<int>)new int[1] { GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"] }))
			{
				EndSelf(skill);
			}
		}
	}

	public override void OnEnd(Skill skill)
	{
		MontageActive = false;
		ClearParryWeakTask();
		RemoveCanLandEventListener();
	}

	private void ApplyStartBranch(Skill skill)
	{
		BaseTagComponent component = Entity.GetComponent<BaseTagComponent>();
		if (component == null || !component.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.特殊机制.居合叠层"]))
		{
			AddBuffs(skill, new long[1] { 1108409000L });
			CreateSkillBullet(skill, "1108124003");
			return;
		}
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.特殊机制.3层印记"]))
		{
			AddBuffs(skill, new long[2] { 1108409000L, 1108101702L });
		}
		else if (component.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.特殊机制.2层印记"]))
		{
			AddBuffs(skill, new long[4] { 1108201005L, 1108401003L, 1108409003L, 1108101702L });
		}
		else if (component.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.特殊机制.1层印记"]))
		{
			AddBuffs(skill, new long[4] { 1108201004L, 1108401002L, 1108409002L, 1108101702L });
		}
		else
		{
			AddBuffs(skill, new long[4] { 1108201003L, 1108401001L, 1108409001L, 1108101702L });
		}
		CreateSkillBullet(skill, "1108124001");
	}

	private void AddBuffs(Skill skill, long[] buffIds)
	{
		CharacterBuffComponent component = Entity.GetComponent<CharacterBuffComponent>();
		long? num = Entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId();
		if (component != null && num.HasValue && num != 0)
		{
			foreach (long buffId in buffIds)
			{
				AddBuffParam addBuffParam = new AddBuffParam
				{
					InstigatorId = num.Value,
					OuterStackCount = 1,
					PreMessageId = skill.CombatMessageId
				};
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
				defaultInterpolatedStringHandler.AppendLiteral("技能");
				defaultInterpolatedStringHandler.AppendFormatted(skill.SkillId);
				defaultInterpolatedStringHandler.AppendLiteral("GA");
				UClass? abilityClass = skill.AbilityClass;
				defaultInterpolatedStringHandler.AppendFormatted((abilityClass != null) ? ((UnrealUObject)abilityClass).GetName() : null);
				defaultInterpolatedStringHandler.AppendLiteral("的buff添加");
				addBuffParam.Reason = defaultInterpolatedStringHandler.ToStringAndClear();
				component.AddBuff(buffId, addBuffParam);
			}
		}
	}

	private void CreateSkillBullet(Skill skill, string bulletId)
	{
		long? skillContextId = BulletUtil.GetSkillContextId(Entity, skill.SkillId);
		BulletController.Instance.CreateBulletCustomTarget(Entity, bulletId, null, new BulletController.BulletCreateParams
		{
			SkillId = skill.SkillId,
			SkillContextId = skillContextId,
			SyncType = EBulletSyncType.SyncCreate,
			BattleContext = skill.BattleContext
		}, skillContextId, EBulletCreateSource.Skill);
	}

	private int GetJvheStage()
	{
		return BlackboardController.Instance.GetIntValueByEntity(((ObjectBase)Entity).Id, "居合段数").GetValueOrDefault();
	}

	private void SetJvheStage(int value)
	{
		BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)Entity).Id, "居合段数", value);
	}

	private void PlayJvheMontage(Skill skill, int montageIndex, int nextStage)
	{
		MontageActive = true;
		if (!SkillComp.PlaySkillMontage(montageIndex, "", 0f, (bool isInterrupted) =>
		{
			EndSelf(skill);
		}, (bool isInterrupted) =>
		{
			EndSelf(skill);
		}))
		{
			EndSelf(skill);
			return;
		}
		SetJvheStage(nextStage);
		RegisterParryWeakListener();
		RegisterCanLandEventListener();
	}

	private void RegisterParryWeakListener()
	{
		ClearParryWeakTask();
		ParryWeakTask = Entity.GetComponent<BaseTagComponent>()?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.事件相关.弹反成功弱"], OnParryWeak);
	}

	private void ClearParryWeakTask()
	{
		ParryWeakTask?.EndTask();
		ParryWeakTask = null;
	}

	private void OnParryWeak(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			ClearParryWeakTask();
			DestroyGpBullets();
		}
	}

	private void DestroyGpBullets()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int id = ((ObjectBase)Entity).Id;
		BulletController.Instance.DestroySpecifiedBullet(id, new FName("绯雪二形态-空中居合-GP子弹（无伤害）"));
		BulletController.Instance.DestroySpecifiedBullet(id, new FName("绯雪二形态-空中居合-GP拼刀子弹（无伤害）"));
	}

	private void RegisterCanLandEventListener()
	{
		BaseAbilityComponent component = Entity.GetComponent<BaseAbilityComponent>();
		if (component != null && !CanLandListenerActive)
		{
			component.AddGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.事件相关.可接地"], OnCanLandEvent);
			CanLandListenerActive = true;
		}
	}

	private void RemoveCanLandEventListener()
	{
		if (CanLandListenerActive)
		{
			CanLandListenerActive = false;
			Entity.GetComponent<BaseAbilityComponent>()?.RemoveGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.事件相关.可接地"], OnCanLandEvent);
		}
	}

	private void OnCanLandEvent(int tagId, FGameplayEventData payload)
	{
		CanLand = true;
		RemoveCanLandEventListener();
	}
}
