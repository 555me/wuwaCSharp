using System;
using System.Collections.Generic;

public class DamageTransferRecipients(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private Entity[] ToughAppliers = Array.Empty<Entity>();

	private bool TargetIsOwner;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length <= 2 || string.IsNullOrEmpty(extraEffectParameters_[2]))
		{
			ToughAppliers = Array.Empty<Entity>();
			return;
		}
		List<Entity> list = new List<Entity>();
		string[] array = extraEffectParameters_[2].Split('#');
		for (int i = 0; i < array.Length; i++)
		{
			EDamageTransferType eDamageTransferType = (EDamageTransferType)int.Parse(array[i]);
			Entity entityByApplierType = GetEntityByApplierType(eDamageTransferType);
			SetTargetIsOwnerFlag(eDamageTransferType);
			if (entityByApplierType != null)
			{
				list.Add(entityByApplierType);
			}
		}
		ToughAppliers = list.ToArray();
	}

	private Entity? GetEntityByApplierType(EDamageTransferType applierType)
	{
		Entity? exactOwnerEntity = ExactOwnerEntity;
		if (exactOwnerEntity != null && exactOwnerEntity.GetComponent<BaseBuffComponent>()?.IsTeamBuffComponent() == true)
		{
			if (applierType != EDamageTransferType.Instigator)
			{
				_ = 1;
				return null;
			}
			return (Entity?)(object)InstigatorEntity?.Entity;
		}
		return applierType switch
		{
			EDamageTransferType.Owner => OwnerEntity, 
			EDamageTransferType.Instigator => (Entity?)(object)InstigatorEntity?.Entity, 
			_ => (Entity?)null, 
		};
	}

	private void SetTargetIsOwnerFlag(EDamageTransferType applierType)
	{
		if (applierType == EDamageTransferType.Owner)
		{
			TargetIsOwner = true;
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return ToughAppliers;
	}

	public override string GetDebugEffectString()
	{
		string text = string.Empty;
		for (int i = 0; i < ToughAppliers.Length; i++)
		{
			if (i > 0)
			{
				text += ",";
			}
			text += (object)ToughAppliers[i];
		}
		return "获取伤害结算属性传递对象列表：客户端逻辑-韧性" + text + " ";
	}

	public static HashSet<Entity> ApplyEffects(Entity owner)
	{
		bool flag = false;
		HashSet<Entity> hashSet = new HashSet<Entity>();
		CharacterBuffComponent component = owner.GetComponent<CharacterBuffComponent>();
		ExtraEffectManager extraEffectManager = component?.BuffEffectManager;
		if (extraEffectManager != null)
		{
			foreach (DamageTransferRecipients item in extraEffectManager.FilterById<DamageTransferRecipients>(EExtraEffectId.DamageTransferRecipients))
			{
				if (item.Check(new Partial_RequirementPayload(), component) && item.Execute() is Entity[] array)
				{
					for (int i = 0; i < array.Length; i++)
					{
						hashSet.Add(array[i]);
					}
				}
				flag = true;
			}
		}
		if (flag)
		{
			return hashSet;
		}
		if (component != null && component.IsRoleBuffComponent() && component is RoleBuffComponent roleBuffComponent && roleBuffComponent.HasBuffAuthority())
		{
			PlayerBuffComponent formationBuffComp = roleBuffComponent.GetFormationBuffComp();
			if (formationBuffComp?.BuffEffectManager != null)
			{
				foreach (DamageTransferRecipients item2 in formationBuffComp.BuffEffectManager.FilterById<DamageTransferRecipients>(EExtraEffectId.DamageTransferRecipients))
				{
					if (item2.TargetIsOwner)
					{
						hashSet.Add(owner);
					}
					if (item2.Check(new Partial_RequirementPayload(), component) && item2.Execute() is Entity[] array2)
					{
						for (int j = 0; j < array2.Length; j++)
						{
							hashSet.Add(array2[j]);
						}
					}
				}
			}
		}
		return hashSet;
	}
}
