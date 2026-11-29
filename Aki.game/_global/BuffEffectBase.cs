using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.Protocol.Summon;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;

public abstract class BuffEffectBase
{
	public long BuffId = -1L;

	protected int LoopLock = -1;

	protected int Level;

	protected int ServerId = -1;

	protected int InstigatorEntityId;

	protected int OpponentEntityId;

	protected IBuffComponent? OwnerBuffComponent;

	protected readonly RequireAndLimits RequireAndLimits;

	protected EntityHandle? InstigatorEntity => CreatureModel.Instance.GetEntityById(InstigatorEntityId);

	protected long InstigatorCreatureId
	{
		get
		{
			EntityHandle? instigatorEntity = InstigatorEntity;
			long? num;
			if (instigatorEntity == null)
			{
				num = null;
			}
			else
			{
				WorldEntity? entity = instigatorEntity.Entity;
				num = ((entity == null) ? ((long?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.GetCreatureDataId());
			}
			long? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public CharacterBuffComponent? InstigatorBuffComponent
	{
		get
		{
			EntityHandle? instigatorEntity = InstigatorEntity;
			if (instigatorEntity == null)
			{
				return null;
			}
			WorldEntity? entity = instigatorEntity.Entity;
			if (entity == null)
			{
				return null;
			}
			return ((Entity)entity).GetComponent<CharacterBuffComponent>();
		}
	}

	protected Entity? OpponentEntity => EntitySystem.Instance.Get(OpponentEntityId);

	protected CharacterBuffComponent? OpponentBuffComponent
	{
		get
		{
			Entity? opponentEntity = OpponentEntity;
			if (opponentEntity == null)
			{
				return null;
			}
			return opponentEntity.GetComponent<CharacterBuffComponent>();
		}
	}

	protected Entity? OwnerEntity => OwnerBuffComponent?.GetEntity();

	protected Entity? ExactOwnerEntity => OwnerBuffComponent?.GetExactEntity();

	protected ExtraEffectManager? OwnerEffectManager => OwnerBuffComponent?.BuffEffectManager;

	public BuffEffectBase(RequireAndLimits requireAndLimits)
	{
		RequireAndLimits = requireAndLimits;
	}

	protected virtual void InitParameters(ExtraEffectParameters parameters)
	{
	}

	protected virtual bool CheckExecutable()
	{
		return true;
	}

	protected virtual bool CheckAuthority()
	{
		return OwnerBuffComponent?.HasBuffAuthority() ?? false;
	}

	protected bool IsPlayerBuff()
	{
		return OwnerBuffComponent is PlayerBuffComponent;
	}

	protected bool CheckLoop()
	{
		if (LoopLock == Time.Instance.Frame)
		{
			return false;
		}
		return true;
	}

	protected bool CheckRequirements(Partial_RequirementPayload context)
	{
		if (RequireAndLimits.Requirements.Length == 0)
		{
			return true;
		}
		if (RequireAndLimits.CheckType == ERequirementsCheckType.AND)
		{
			IRequirement[] requirements = RequireAndLimits.Requirements;
			foreach (IRequirement requirement in requirements)
			{
				if (!CheckOneRequire(requirement, context))
				{
					return false;
				}
			}
			return true;
		}
		if (RequireAndLimits.CheckType == ERequirementsCheckType.OR)
		{
			IRequirement[] requirements = RequireAndLimits.Requirements;
			foreach (IRequirement requirement2 in requirements)
			{
				if (CheckOneRequire(requirement2, context))
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private bool CheckOneRequire(IRequirement requirement, Partial_RequirementPayload context)
	{
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Expected I4, but got Unknown
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Unknown result type (might be due to invalid IL or missing references)
		//IL_0817: Invalid comparison between I4 and Unknown
		switch (requirement.Type)
		{
		case EExtraEffectRequire.SpecifiedSkillId:
		{
			if (!context.SkillId.HasValue || !(requirement is RequirementSkillId requirementSkillId))
			{
				return false;
			}
			int value9 = context.SkillId.Value;
			for (int num17 = 0; num17 < requirementSkillId.SkillIds.Length; num17++)
			{
				if (requirementSkillId.SkillIds[num17] == value9)
				{
					return true;
				}
			}
			return false;
		}
		case EExtraEffectRequire.SpecifiedSkillGenre:
		{
			if (context.SkillGenres == null || !(requirement is RequirementSkillGenre requirementSkillGenre))
			{
				return false;
			}
			for (int num11 = 0; num11 < context.SkillGenres.Count; num11++)
			{
				for (int num12 = 0; num12 < requirementSkillGenre.SkillGenres.Length; num12++)
				{
					if (requirementSkillGenre.SkillGenres[num12] == (int)context.SkillGenres[num11])
					{
						return true;
					}
				}
			}
			return false;
		}
		case EExtraEffectRequire.SpecifiedLifeInterval:
			if (!(requirement is RequirementAttributeInterval { RequireInterval: var requireInterval } requirementAttributeInterval))
			{
				return false;
			}
			return requireInterval.CheckActiveness(GetRequirementSpecifiedTarget(requirementAttributeInterval.RequireTargetType)?.GetAttributeComponent());
		case EExtraEffectRequire.SpecifiedSmashType:
		{
			if (!context.SmashType.HasValue || !(requirement is RequirementSmashType requirementSmashType))
			{
				return false;
			}
			int value6 = context.SmashType.Value;
			for (int num14 = 0; num14 < requirementSmashType.SmashTypes.Length; num14++)
			{
				if (requirementSmashType.SmashTypes[num14] == value6)
				{
					return true;
				}
			}
			return false;
		}
		case EExtraEffectRequire.SpecifiedBulletId:
		{
			if (!context.BulletId.HasValue || !(requirement is RequirementBulletId requirementBulletId))
			{
				return false;
			}
			long value5 = context.BulletId.Value;
			for (int num13 = 0; num13 < requirementBulletId.BulletIds.Length; num13++)
			{
				if (requirementBulletId.BulletIds[num13] == value5)
				{
					return true;
				}
			}
			return false;
		}
		case EExtraEffectRequire.SpecifiedDamageId:
		{
			if (!context.DamageId.HasValue || !(requirement is RequirementDamageId requirementDamageId))
			{
				return false;
			}
			long value3 = context.DamageId.Value;
			for (int num7 = 0; num7 < requirementDamageId.DamageIds.Length; num7++)
			{
				if (requirementDamageId.DamageIds[num7] == value3)
				{
					return true;
				}
			}
			return false;
		}
		case EExtraEffectRequire.ShouldCritical:
			if (!(requirement is RequirementCritical { IsCritical: var isCritical }))
			{
				return false;
			}
			return isCritical == context.IsCritical;
		case EExtraEffectRequire.SpecifiedElementType:
		{
			if (!context.ElementType.HasValue || !(requirement is RequirementElementType requirementElementType))
			{
				return false;
			}
			EElementType value8 = context.ElementType.Value;
			for (int num16 = 0; num16 < requirementElementType.ElementTypes.Length; num16++)
			{
				if (requirementElementType.ElementTypes[num16] == value8)
				{
					return true;
				}
			}
			return false;
		}
		case EExtraEffectRequire.SpecifiedWeaponType:
		{
			if (!context.WeaponType.HasValue || !(requirement is RequirementWeaponType requirementWeaponType))
			{
				return false;
			}
			int value = context.WeaponType.Value;
			for (int i = 0; i < requirementWeaponType.WeaponTypes.Length; i++)
			{
				if (requirementWeaponType.WeaponTypes[i] == value)
				{
					return true;
				}
			}
			return false;
		}
		case EExtraEffectRequire.SpecifiedTagExistence:
			if (!(requirement is RequirementTagExistence requirementTagExistence))
			{
				return false;
			}
			return (GetRequirementSpecifiedTarget(requirementTagExistence.RequireTargetType)?.GetTagComponent())?.HasAnyTag((IEnumerable<int>)requirementTagExistence.RequireTagContainer) == requirementTagExistence.IsExist;
		case EExtraEffectRequire.SpecifiedPartTag:
			if (!(requirement is RequirementPartTag requirementPartTag))
			{
				return false;
			}
			return GameplayTagUtils.Contains((IEnumerable<int>)requirementPartTag.RequirePartTags, context.PartTag.GetValueOrDefault());
		case EExtraEffectRequire.SpecifiedBulletTag:
			if (!(requirement is RequirementBulletTag { RequireBulletTags: var requireBulletTags }))
			{
				return false;
			}
			return GameplayTagUtils.HasAny((IEnumerable<int>)requireBulletTags, (IEnumerable<int>)(context.BulletTags ?? Array.Empty<int>()));
		case EExtraEffectRequire.SpecifiedDamageGenre:
		{
			if (!context.DamageType.HasValue || !(requirement is RequirementDamageGenre requirementDamageGenre))
			{
				return false;
			}
			int value2 = context.DamageType.Value;
			for (int num6 = 0; num6 < requirementDamageGenre.DamageTypes.Length; num6++)
			{
				if (requirementDamageGenre.DamageTypes[num6] == value2)
				{
					return true;
				}
			}
			return false;
		}
		case EExtraEffectRequire.DamageSubType:
		{
			if (!(requirement is RequirementDamageSubType requirementDamageSubType))
			{
				return false;
			}
			IReadOnlyList<int> readOnlyList = context.DamageSubTypes ?? Array.Empty<int>();
			switch (requirementDamageSubType.IncludeType)
			{
			case ERequirementsIncludeType.HasAll:
			{
				for (int n = 0; n < requirementDamageSubType.DamageSubTypes.Length; n++)
				{
					bool flag = false;
					for (int num = 0; num < readOnlyList.Count; num++)
					{
						if (requirementDamageSubType.DamageSubTypes[n] == readOnlyList[num])
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						return false;
					}
				}
				return true;
			}
			case ERequirementsIncludeType.NotHasAll:
			{
				for (int l = 0; l < requirementDamageSubType.DamageSubTypes.Length; l++)
				{
					for (int m = 0; m < readOnlyList.Count; m++)
					{
						if (requirementDamageSubType.DamageSubTypes[l] == readOnlyList[m])
						{
							return false;
						}
					}
				}
				return true;
			}
			case ERequirementsIncludeType.NotHasSome:
			{
				for (int num2 = 0; num2 < requirementDamageSubType.DamageSubTypes.Length; num2++)
				{
					bool flag2 = false;
					for (int num3 = 0; num3 < readOnlyList.Count; num3++)
					{
						if (requirementDamageSubType.DamageSubTypes[num2] == readOnlyList[num3])
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						return true;
					}
				}
				return false;
			}
			default:
			{
				for (int j = 0; j < requirementDamageSubType.DamageSubTypes.Length; j++)
				{
					for (int k = 0; k < readOnlyList.Count; k++)
					{
						if (requirementDamageSubType.DamageSubTypes[j] == readOnlyList[k])
						{
							return true;
						}
					}
				}
				return false;
			}
			}
		}
		case EExtraEffectRequire.MonsterGenre:
		{
			if (!(requirement is RequirementMonsterGenre requirementMonsterGenre))
			{
				return false;
			}
			IBuffComponent? requirementSpecifiedTarget = GetRequirementSpecifiedTarget(requirementMonsterGenre.RequireTargetType);
			Nullable val3;
			if (requirementSpecifiedTarget == null)
			{
				val3 = null;
			}
			else
			{
				Entity? entity = requirementSpecifiedTarget.GetEntity();
				val3 = ((entity == null) ? ((Nullable)null) : entity.GetComponent<CreatureDataComponent>()?.GetMonsterMatchType());
			}
			Nullable val4 = val3;
			if (!val4.HasValue)
			{
				return false;
			}
			int num8 = (int)val4.Value;
			for (int num9 = 0; num9 < requirementMonsterGenre.MonsterGenres.Length; num9++)
			{
				if (requirementMonsterGenre.MonsterGenres[num9] == num8)
				{
					return true;
				}
			}
			return false;
		}
		case EExtraEffectRequire.BuffStackCount:
		{
			if (!(requirement is RequirementBuffStackCount requirementBuffStackCount))
			{
				return false;
			}
			IBuffComponent requirementSpecifiedTarget2 = GetRequirementSpecifiedTarget(requirementBuffStackCount.RequireTargetType);
			if (requirementSpecifiedTarget2 == null)
			{
				return false;
			}
			int buffTotalStackById = requirementSpecifiedTarget2.GetBuffTotalStackById(requirementBuffStackCount.BuffId);
			if (buffTotalStackById >= requirementBuffStackCount.MinStack)
			{
				return buffTotalStackById <= requirementBuffStackCount.MaxStack;
			}
			return false;
		}
		case EExtraEffectRequire.SpecifiedFollowTagExistence:
		{
			if (!(requirement is RequirementFollowTagExistence requirementFollowTagExistence))
			{
				return false;
			}
			Entity val5 = GetRequirementSpecifiedTarget(requirementFollowTagExistence.RequireTargetType)?.GetEntity();
			if (val5 == null)
			{
				return false;
			}
			EntityHandle? summonedEntity = SummonedEntityUtil.GetSummonedEntity(val5, requirementFollowTagExistence.SummonType, requirementFollowTagExistence.SummonIndex);
			object obj;
			if (summonedEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = summonedEntity.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseTagComponent>() : null);
			}
			return ((BaseTagComponent)obj)?.HasAnyTag((IEnumerable<int>)requirementFollowTagExistence.RequireTagContainer) == requirementFollowTagExistence.IsExist;
		}
		case EExtraEffectRequire.CalculateType:
		{
			if (!context.CalculateType.HasValue || !(requirement is RequirementCalculationType requirementCalculationType))
			{
				return false;
			}
			int value4 = context.CalculateType.Value;
			for (int num10 = 0; num10 < requirementCalculationType.CalculationTypes.Length; num10++)
			{
				if (requirementCalculationType.CalculationTypes[num10] == (ECalculationType)value4)
				{
					return true;
				}
			}
			return false;
		}
		case EExtraEffectRequire.BattleFlags:
		{
			if (!(requirement is RequirementBattleFlags requirementBattleFlags) || context.BattleFlags == null)
			{
				return false;
			}
			for (int num4 = 0; num4 < requirementBattleFlags.BattleFlags.Length; num4++)
			{
				string text = requirementBattleFlags.BattleFlags[num4];
				for (int num5 = 0; num5 < context.BattleFlags.Count; num5++)
				{
					if (context.BattleFlags[num5] == text)
					{
						return true;
					}
				}
			}
			return false;
		}
		case EExtraEffectRequire.DamageSourceType:
		{
			if (!(requirement is RequirementDamageSourceType requirementDamageSourceType))
			{
				return false;
			}
			bool flag3 = false;
			if (context.SourceType.HasValue)
			{
				DamageSourceType value7 = context.SourceType.Value;
				for (int num15 = 0; num15 < requirementDamageSourceType.DamageSourceTypes.Length; num15++)
				{
					if ((int)requirementDamageSourceType.DamageSourceTypes[num15] == (int)value7)
					{
						flag3 = true;
						break;
					}
				}
			}
			if (!requirementDamageSourceType.CheckInclude)
			{
				return !flag3;
			}
			return flag3;
		}
		case EExtraEffectRequire.ChangeWeaknessType:
			if (!(requirement is RequirementChangeWeaknessType { ChangeWeaknessType: var changeWeaknessType }))
			{
				return false;
			}
			return changeWeaknessType == context.ChangeWeaknessType;
		case EExtraEffectRequire.Relationship:
		{
			if (!(requirement is RequirementRelationship requirementRelationship))
			{
				return false;
			}
			Entity val = GetRequirementSpecifiedTarget(requirementRelationship.RequireTargetType1)?.GetEntity();
			Entity val2 = GetRequirementSpecifiedTarget(requirementRelationship.RequireTargetType2)?.GetEntity();
			if (val == null || val2 == null)
			{
				return false;
			}
			CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
			CreatureDataComponent component2 = val2.GetComponent<CreatureDataComponent>();
			if (component == null || component2 == null)
			{
				return false;
			}
			return requirementRelationship.Relationship == CampUtils.GetCampRelationship(component.GetEntityCamp(), component2.GetEntityCamp());
		}
		default:
			return true;
		}
	}

	private IBuffComponent? GetRequirementSpecifiedTarget(ERequirementTargetType targetType)
	{
		return targetType switch
		{
			ERequirementTargetType.Self => OwnerBuffComponent, 
			ERequirementTargetType.Target => OpponentBuffComponent, 
			ERequirementTargetType.BuffInstigator => InstigatorBuffComponent, 
			_ => null, 
		};
	}

	public string GetDebugTargetString(ERequirementTargetType targetType)
	{
		return string.Empty;
	}

	public string GetDebugFollowTypeString(ESummonType followType)
	{
		return string.Empty;
	}

	public virtual string GetDebugRequireString()
	{
		return string.Empty;
	}

	public virtual string GetDebugEffectString()
	{
		return string.Empty;
	}

	public virtual string GetDebugString()
	{
		return string.Empty;
	}

	public virtual void OnBuffStackOverflow(ActiveBuffInternal buff, int oldStack, int newStack, int stackLimitMax)
	{
	}

	protected virtual void DoBuffStackOverflow(int oldStack, int newStack, int stackLimitMax)
	{
	}
}
