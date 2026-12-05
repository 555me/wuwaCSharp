using System;
using Aki.Config;
using Aki.Protocol;

public class UseBuffItemRoleData
{
	private const int TEN_THOUSANDTH_RATIO = 10000;

	public readonly string RoleName;

	public readonly int Position;

	public readonly int RoleConfigId;

	public float CurrentAttribute;

	public readonly float MaxAttribute;

	public readonly int UseItemConfigId;

	public readonly int RoleLevel;

	private int UseItemCountInternal;

	public readonly Entity Entity;

	public int UseItemCount => UseItemCountInternal;

	public UseBuffItemRoleData(string roleName, int position, int roleConfigId, int roleLevel, float currentAttribute, float maxAttribute, int useItemConfigId, Entity entity)
	{
		RoleName = roleName;
		Position = position;
		RoleConfigId = roleConfigId;
		RoleLevel = roleLevel;
		CurrentAttribute = currentAttribute;
		MaxAttribute = maxAttribute;
		UseItemConfigId = useItemConfigId;
		Entity = entity;
	}

	public void SetCurrentAttribute(float currentAttribute)
	{
		CurrentAttribute = currentAttribute;
	}

	public void SetUseItemCount(int useItemCount)
	{
		UseItemCountInternal = useItemCount;
	}

	public void AddUseItemCount()
	{
		if (InventoryModel.Instance.GetItemCountByConfigId(UseItemConfigId) > UseItemCountInternal)
		{
			UseItemCountInternal++;
		}
	}

	public void ReduceUseItemCount()
	{
		if (UseItemCountInternal > 1)
		{
			UseItemCountInternal--;
		}
	}

	public int GetUseItemMaxCount()
	{
		InventoryModel instance = InventoryModel.Instance;
		int itemCountByConfigId = instance.GetItemCountByConfigId(UseItemConfigId);
		int useCountLimit = instance.GetItemDataBaseByConfigId(UseItemConfigId)[0].GetUseCountLimit();
		if (useCountLimit > 0)
		{
			return Math.Min(itemCountByConfigId, useCountLimit);
		}
		return itemCountByConfigId;
	}

	public bool IsMaxItemCount()
	{
		return UseItemCountInternal >= GetUseItemMaxCount();
	}

	public bool IsMinItemCount()
	{
		return UseItemCountInternal <= 1;
	}

	public float GetPreviewAttribute()
	{
		return Math.Min(GetAddAttribute() + CurrentAttribute, MaxAttribute);
	}

	public float GetPreviewAttributeNoLimit()
	{
		return GetAddAttribute() + CurrentAttribute;
	}

	public float GetAddAttribute()
	{
		return (float)Math.Floor((GetBuffItemCureHealth(UseItemConfigId, Entity) * (double)UseItemCountInternal).Value);
	}

	public int GetEntityId()
	{
		if (Entity == null)
		{
			return -1;
		}
		return ((ObjectBase)Entity).Id;
	}

	private double? GetBuffItemCureHealth(int itemConfigId, Entity entity)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Buff[] buffItemBuffConfig = BuffItemConfig.Instance.GetBuffItemBuffConfig(itemConfigId);
		if (buffItemBuffConfig == null)
		{
			return null;
		}
		double num = 0.0;
		Buff[] array = buffItemBuffConfig;
		foreach (Buff buffConfig in array)
		{
			num += GetBuffCureHealth(buffConfig, entity);
		}
		return num;
	}

	private double GetBuffCureHealth(Buff buffConfig, Entity entity)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		BuffItemConfig instance = BuffItemConfig.Instance;
		string[] array = buffConfig.ExtraEffectParameters();
		switch (buffConfig.ExtraEffectID)
		{
		case 0:
		{
			long[] array3 = buffConfig.RoutineExpirationEffects();
			foreach (long buffId in array3)
			{
				num += GetBuffCureHealth(instance.GetBuffConfig(((ObjectBase)entity).Id, buffId).Value, entity);
			}
			return num;
		}
		case 4:
		{
			string[] array2 = array;
			foreach (string text in array2)
			{
				Nullable damageConfig = instance.GetDamageConfig(((ObjectBase)entity).Id, int.Parse(text));
				if (!damageConfig.HasValue)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("结算表Id", text);
					buffer[1] = ("Buff配置", buffConfig);
					instance2.Warn((ELogModule)110, (ELogAuthor)38, "计算Buff道具治疗生命数值时，找不到结算表对应配置", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					Damage value = damageConfig.Value;
					float attributeByRelatedProperty = GetAttributeByRelatedProperty(entity, value.RelatedProperty);
					value = damageConfig.Value;
					int num3 = value.CureBaseValue()[0];
					value = damageConfig.Value;
					int num4 = value.RateLv()[0];
					int num5 = num4 / 10000;
					float num6 = (float)num3 + attributeByRelatedProperty * (float)num5;
					num += (double)num6;
				}
			}
			return num;
		}
		case 101:
		{
			if (array.Length < 2)
			{
				return num;
			}
			BaseAttributeComponent component = entity.GetComponent<BaseAttributeComponent>();
			int num2 = int.Parse(array[0]) / 10000;
			float currentValue = component.GetCurrentValue((EAttributeType)2);
			num += (double)((float)num2 * currentValue + (float)int.Parse(array[1]));
			break;
		}
		}
		return num;
	}

	private float GetAttributeByRelatedProperty(Entity entity, int relatedProperty)
	{
		return entity.GetComponent<BaseAttributeComponent>().GetCurrentValue((EAttributeType)relatedProperty);
	}
}
