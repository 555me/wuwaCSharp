using System.Runtime.CompilerServices;
using UnrealEngine;

public class CodeSkill_Feixue_Jvhe : CodeSkillBase
{
	private const int JVHE_MONTAGE_INDEX = 0;

	private const int JVHE_SECOND_MONTAGE_INDEX = 1;

	private const string JVHE_STAGE_BLACKBOARD_KEY = "居合段数";

	private const string JVHE_BULLET_ID = "1108122001";

	private const string JVHE_NO_STACK_BULLET_ID = "1108122003";

	private const string GP_BULLET_NAME = "绯雪二形态-地面居合-GP子弹（无伤害）";

	private const string GP_PARRY_BULLET_NAME = "绯雪二形态-地面居合-GP拼刀子弹（无伤害）";

	private ITagTask? ParryWeakTask;

	public CodeSkill_Feixue_Jvhe(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnBegin(Skill skill)
	{
		ClearParryWeakTask();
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

	public override void OnEnd(Skill skill)
	{
		ClearParryWeakTask();
	}

	private void ApplyStartBranch(Skill skill)
	{
		BaseTagComponent component = Entity.GetComponent<BaseTagComponent>();
		if (component == null || !component.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.特殊机制.居合叠层"]))
		{
			AddBuffs(skill, new long[1] { 1108409000L });
			CreateSkillBullet(skill, "1108122003");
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
		CreateSkillBullet(skill, "1108122001");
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
		BulletController.Instance.DestroySpecifiedBullet(id, new FName("绯雪二形态-地面居合-GP子弹（无伤害）"));
		BulletController.Instance.DestroySpecifiedBullet(id, new FName("绯雪二形态-地面居合-GP拼刀子弹（无伤害）"));
	}
}
