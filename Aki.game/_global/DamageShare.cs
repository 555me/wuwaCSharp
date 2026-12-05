using System;
using System.Collections.Generic;
using Aki.Config;

public class DamageShare : BuffEffect
{
	public EDamageShareType ShareType;

	public float ShareRate;

	public DamageShare(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		float[] extraEffectGrowParameters = parameters.ExtraEffectGrowParameters1;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0)
		{
			ShareType = (EDamageShareType)int.Parse(extraEffectParameters_[0]);
		}
		else
		{
			ShareType = EDamageShareType.All;
		}
		ShareRate = AbilityUtils.GetLevelValue(extraEffectGrowParameters, Level, 0f) * 0.0001f;
	}

	public static void ApplyBuffShare(Entity victim, Damage damageData, IBuffDamageParam damageParam, Partial_RequirementPayload payload, long contextId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (num3, extraRate) in GetShareRateMap(victim, damageData))
		{
			Entity val = EntitySystem.Instance.Get(num3);
			Nullable val2 = ((val == null) ? ((Nullable)null) : val.CheckGetComponent<BaseActorComponent>()?.ActorLocation);
			BaseDamageComponent baseDamageComponent = ((val != null) ? val.CheckGetComponent<BaseDamageComponent>() : null);
			if (baseDamageComponent != null && val2.HasValue)
			{
				BuffDamageParam damageParam2 = new BuffDamageParam(damageParam, val2.Value);
				baseDamageComponent.ExecuteBuffShareDamage(damageParam2, payload, extraRate, contextId);
			}
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (parameters.Length == 0 || !(parameters[0] is Damage val))
		{
			return ((int?)null, 0f);
		}
		if (InstigatorEntityId == ((ObjectBase)OwnerEntity).Id)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)20, "[DamageShare] Cannot Share damage to oneself.", new ReadOnlySpan<(string, object)>(("entityId", (object)InstigatorEntityId)));
			return ((int?)null, 0f);
		}
		if (!IsShareable((ECalculationType)val.CalculateType))
		{
			return null;
		}
		return (InstigatorEntityId, ShareRate);
	}

	protected bool IsShareable(ECalculationType calculateType)
	{
		return ShareType switch
		{
			EDamageShareType.OnlyHeal => calculateType == ECalculationType.Heal, 
			EDamageShareType.OnlyHurt => calculateType == ECalculationType.Hurt, 
			_ => true, 
		};
	}

	protected static Dictionary<int, float> GetShareRateMap(Entity victim, Damage damageData)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		BaseBuffComponent component = victim.GetComponent<BaseBuffComponent>();
		IEnumerable<DamageShare> enumerable = component.BuffEffectManager.FilterById<DamageShare>(EExtraEffectId.ShareDamage);
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		foreach (DamageShare item5 in enumerable)
		{
			if (item5.Check(new Partial_RequirementPayload(), component) && item5.Execute(damageData) is (int?, float) { Item1: var item, Item2: var item2 } && item.HasValue)
			{
				float valueOrDefault = dictionary.GetValueOrDefault(item.Value, 0f);
				dictionary[item.Value] = item2 + valueOrDefault;
			}
		}
		if (component.IsRoleBuffComponent() && component is RoleBuffComponent roleBuffComponent && roleBuffComponent.HasBuffAuthority())
		{
			foreach (DamageShare item6 in roleBuffComponent.GetFormationBuffComp().BuffEffectManager.FilterById<DamageShare>(EExtraEffectId.ShareDamage))
			{
				if (item6.Check(new Partial_RequirementPayload(), component) && item6.Execute(damageData) is (int?, float) { Item1: var item3, Item2: var item4 } && item3.HasValue)
				{
					float valueOrDefault2 = dictionary.GetValueOrDefault(item3.Value, 0f);
					dictionary[item3.Value] = item4 + valueOrDefault2;
				}
			}
		}
		return dictionary;
	}
}
