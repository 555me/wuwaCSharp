using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;
using CSharpScript.Game.World.Model;

public class DamageFilter : BuffEffect
{
	private bool Condition;

	[StaticVariableRuleIgnore]
	private static readonly EExtraEffectId[] DamageFilterIds = new EExtraEffectId[1] { EExtraEffectId.DamageFilter };

	public DamageFilter(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		Condition = bool.Parse((((extraEffectParameters_ != null && extraEffectParameters_.Length != 0) ? extraEffectParameters_[0] : "0") == "1") ? "true" : "false");
	}

	public override object? OnExecute(params object[] parameters)
	{
		return !Condition;
	}

	public static bool ApplyEffects(Entity attackerEntity, Entity targetEntity, string bulletId, IReadOnlyList<int> bulletTags, int skillId, long damageId, IReadOnlyList<string>? battleFlags)
	{
		BaseBuffComponent component = attackerEntity.GetComponent<BaseBuffComponent>();
		BaseBuffComponent component2 = targetEntity.GetComponent<BaseBuffComponent>();
		if (component == null || component2 == null)
		{
			return false;
		}
		if (!component2.BuffEffectManager.HasAnyById(DamageFilterIds))
		{
			return false;
		}
		BaseSkillComponent component3 = attackerEntity.GetComponent<BaseSkillComponent>();
		RequirementPayload requirementPayload = new RequirementPayload();
		if (skillId != 0)
		{
			requirementPayload.SkillId = skillId;
			requirementPayload.SkillGenres = component3.GetSkillGenres(skillId);
		}
		DamageSnapshot damageSnapshot = ((damageId != 0L) ? DamageModel.Instance.GetDamageSnapshotById(damageId) : null);
		if (damageSnapshot != null)
		{
			requirementPayload.DamageType = damageSnapshot.Type;
			requirementPayload.DamageSubTypes = damageSnapshot.SubTypes;
			requirementPayload.CalculateType = damageSnapshot.CalculateType;
			requirementPayload.SmashType = damageSnapshot.SmashType;
			requirementPayload.ElementType = (EElementType)(((int?)ModifyDamageElement.ApplyEffects(component, damageSnapshot.Id)) ?? damageSnapshot.Element);
		}
		requirementPayload.BulletId = long.Parse(bulletId);
		requirementPayload.BulletTags = bulletTags;
		requirementPayload.BattleFlags = battleFlags ?? Array.Empty<string>();
		requirementPayload.WeaponType = attackerEntity.GetComponent<RoleGrowComponent>()?.GetWeaponType() ?? (-2);
		foreach (DamageFilter item in component2.BuffEffectManager.FilterById<DamageFilter>(EExtraEffectId.DamageFilter))
		{
			if (item.Check(requirementPayload, component) == ((bool?)item.Execute() == true))
			{
				return true;
			}
		}
		return false;
	}
}
