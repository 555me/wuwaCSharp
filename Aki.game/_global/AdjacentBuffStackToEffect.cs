using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class AdjacentBuffStackToEffect(RequireAndLimits requireAndLimits) : PeriodExecution(requireAndLimits)
{
	private float Distance;

	private EAuraTargetFilter[] CampFilter = Array.Empty<EAuraTargetFilter>();

	private long[] BuffIds = Array.Empty<long>();

	private int AttributeId;

	private float RatePerTenThousand;

	private long[] ConvertedBuffIds = Array.Empty<long>();

	private float[] ConvertedBuffRatios = Array.Empty<float>();

	private EAdjacentBuffConvertedStackCalculateMethod ConvertedStackCalculateMethod;

	private bool HasWarned;

	private readonly List<EntityHandle> EntityHandleList = new List<EntityHandle>();

	private bool NeedInstigator;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length < 5)
		{
			return;
		}
		Distance = float.Parse(extraEffectParameters_[0]);
		if (!string.IsNullOrEmpty(extraEffectParameters_[1]))
		{
			string[] array = extraEffectParameters_[1].Split('#');
			CampFilter = new EAuraTargetFilter[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				CampFilter[i] = (EAuraTargetFilter)int.Parse(array[i].Trim());
			}
		}
		else
		{
			CampFilter = new EAuraTargetFilter[1] { EAuraTargetFilter.EnemyOfOwner };
		}
		if (!string.IsNullOrEmpty(extraEffectParameters_[2]))
		{
			string[] array2 = extraEffectParameters_[2].Split('#');
			BuffIds = new long[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				BuffIds[j] = long.Parse(array2[j].Trim());
			}
		}
		else
		{
			BuffIds = Array.Empty<long>();
		}
		AttributeId = int.Parse(extraEffectParameters_[3]);
		RatePerTenThousand = float.Parse(extraEffectParameters_[4]);
		if (extraEffectParameters_.Length > 5 && !string.IsNullOrEmpty(extraEffectParameters_[5]) && extraEffectParameters_[5].Trim() != "0")
		{
			string[] array3 = extraEffectParameters_[5].Split('#');
			List<long> list = new List<long>();
			for (int k = 0; k < array3.Length; k++)
			{
				if (long.TryParse(array3[k].Trim(), out var result) && result > 0)
				{
					list.Add(result);
				}
			}
			ConvertedBuffIds = list.ToArray();
		}
		else
		{
			ConvertedBuffIds = Array.Empty<long>();
		}
		if (extraEffectParameters_.Length > 6 && !string.IsNullOrEmpty(extraEffectParameters_[6]))
		{
			string[] array4 = extraEffectParameters_[6].Split('#');
			List<float> list2 = new List<float>();
			for (int l = 0; l < array4.Length; l++)
			{
				if (float.TryParse(array4[l].Trim(), out var result2))
				{
					list2.Add(result2);
				}
			}
			ConvertedBuffRatios = list2.ToArray();
		}
		else
		{
			ConvertedBuffRatios = Array.Empty<float>();
		}
		ConvertedStackCalculateMethod = ((extraEffectParameters_.Length > 7) ? ((EAdjacentBuffConvertedStackCalculateMethod)int.Parse(extraEffectParameters_[7])) : EAdjacentBuffConvertedStackCalculateMethod.Add);
		NeedInstigator = false;
		for (int m = 0; m < CampFilter.Length; m++)
		{
			EAuraTargetFilter eAuraTargetFilter = CampFilter[m];
			if (eAuraTargetFilter == EAuraTargetFilter.Instigator || eAuraTargetFilter == EAuraTargetFilter.EnemyOfInstigator || eAuraTargetFilter == EAuraTargetFilter.AllyOfInstigator)
			{
				NeedInstigator = true;
				break;
			}
		}
	}

	protected override bool CheckExecutable()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			return OwnerBuffComponent?.HasBuffAuthority() ?? false;
		}
		return true;
	}

	public override object? OnExecute(params object[] args)
	{
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		Entity ownerEntity = OwnerEntity;
		Vector val = ((ownerEntity == null) ? null : ownerEntity.GetComponent<BaseActorComponent>()?.ActorLocationProxy);
		CreatureDataComponent creatureDataComponent = ((ownerEntity != null) ? ownerEntity.GetComponent<CreatureDataComponent>() : null);
		BaseAttributeComponent baseAttributeComponent = OwnerBuffComponent?.GetAttributeComponent();
		if (val == null || creatureDataComponent == null)
		{
			return null;
		}
		WorldEntity worldEntity = InstigatorEntity?.Entity;
		CreatureDataComponent creatureDataComponent2 = ((worldEntity != null) ? ((Entity)worldEntity).CheckGetComponent<CreatureDataComponent>() : null);
		if (NeedInstigator && creatureDataComponent2 == null)
		{
			if (!HasWarned)
			{
				CombatLog instance = CombatLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("handle", Buff?.Handle);
				buffer[1] = ("buffId", BuffId);
				instance.Warn(CombatLog.EDebugModule.Buff, ownerEntity, "范围buff层数转换效果指定了施加者阵营判断，但施加者不合法", buffer);
				HasWarned = true;
			}
			return null;
		}
		ECamp? instigatorCamp = creatureDataComponent2?.GetEntityCamp();
		CreatureModel.Instance.GetEntitiesInRangeWithLocation(val, Distance, (EEntityTypeQuery)496, EntityHandleList);
		ECamp entityCamp = creatureDataComponent.GetEntityCamp();
		int num = 0;
		for (int i = 0; i < EntityHandleList.Count; i++)
		{
			bool flag = false;
			WorldEntity entity = EntityHandleList[i].Entity;
			if (entity == null || !((ObjectBase)entity).Valid || !((Entity)entity).IsInit)
			{
				continue;
			}
			CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
			CharacterBuffComponent component2 = ((Entity)entity).GetComponent<CharacterBuffComponent>();
			if (component == null || component2 == null)
			{
				continue;
			}
			ECamp targetCamp = (((int)component.GetEntityType() != 0) ? component.GetEntityCamp() : ECamp.Player);
			for (int j = 0; j < CampFilter.Length; j++)
			{
				if (CheckCamp(CampFilter[j], ((ObjectBase)entity).Id, targetCamp, ((ObjectBase)(worldEntity?)).Id, instigatorCamp, ((ObjectBase)ownerEntity).Id, entityCamp))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			for (int k = 0; k < BuffIds.Length; k++)
			{
				ActiveBuffInternal buffById = component2.GetBuffById(BuffIds[k]);
				if (buffById != null)
				{
					num = AccumulateConvertedStackCount(num, buffById.StackCount);
				}
			}
		}
		if (num <= 0)
		{
			return null;
		}
		if (AttributeId != 0 && baseAttributeComponent != null)
		{
			float value = RatePerTenThousand * 0.0001f * (float)num;
			baseAttributeComponent.AddBaseValue((EAttributeType)AttributeId, value);
		}
		if (ConvertedBuffIds.Length == 0 || OwnerBuffComponent == null)
		{
			return null;
		}
		for (int l = 0; l < ConvertedBuffIds.Length; l++)
		{
			if (ConvertedBuffRatios.Length <= l)
			{
				continue;
			}
			float num2 = ConvertedBuffRatios[l];
			if (!(num2 <= 0f))
			{
				int num3 = (int)Math.Floor((float)num * num2 * 0.0001f);
				if (num3 > 0)
				{
					OwnerBuffComponent.AddIterativeBuff(ConvertedBuffIds[l], Buff, num3, isIterable: true, $"Buff{BuffId}范围Buff层数转换添加Buff");
				}
			}
		}
		return null;
	}

	private int AccumulateConvertedStackCount(int currentStackCount, int sourceStackCount)
	{
		EAdjacentBuffConvertedStackCalculateMethod convertedStackCalculateMethod = ConvertedStackCalculateMethod;
		if (convertedStackCalculateMethod != EAdjacentBuffConvertedStackCalculateMethod.Add && convertedStackCalculateMethod == EAdjacentBuffConvertedStackCalculateMethod.Max)
		{
			return Math.Max(currentStackCount, sourceStackCount);
		}
		return currentStackCount + sourceStackCount;
	}

	public bool CheckCamp(EAuraTargetFilter filter, int targetId, ECamp targetCamp, int? instigatorId, ECamp? instigatorCamp, int ownerId, ECamp ownerCamp)
	{
		switch (filter)
		{
		case EAuraTargetFilter.Instigator:
			return targetId == instigatorId;
		case EAuraTargetFilter.Owner:
			return targetId == ownerId;
		case EAuraTargetFilter.AllyOfInstigator:
			if (targetId != instigatorId && instigatorCamp.HasValue)
			{
				return CampUtils.GetCampRelationship(instigatorCamp.Value, targetCamp) == ERelation.Friend;
			}
			return false;
		case EAuraTargetFilter.EnemyOfInstigator:
			if (instigatorCamp.HasValue)
			{
				return CampUtils.GetCampRelationship(instigatorCamp.Value, targetCamp) == ERelation.Enemy;
			}
			return false;
		case EAuraTargetFilter.AllyOfOwner:
			if (targetId != ownerId)
			{
				return CampUtils.GetCampRelationship(ownerCamp, targetCamp) == ERelation.Friend;
			}
			return false;
		case EAuraTargetFilter.EnemyOfOwner:
			return CampUtils.GetCampRelationship(ownerCamp, targetCamp) == ERelation.Enemy;
		default:
			return false;
		}
	}

	public override string GetDebugEffectString()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < CampFilter.Length; i++)
		{
			switch (CampFilter[i])
			{
			case EAuraTargetFilter.Instigator:
				list.Add("施加者");
				break;
			case EAuraTargetFilter.Owner:
				list.Add("持有者");
				break;
			case EAuraTargetFilter.AllyOfInstigator:
				list.Add("施加者的友方");
				break;
			case EAuraTargetFilter.EnemyOfInstigator:
				list.Add("施加者的敌方");
				break;
			case EAuraTargetFilter.AllyOfOwner:
				list.Add("持有者的友方");
				break;
			case EAuraTargetFilter.EnemyOfOwner:
				list.Add("持有者的敌方");
				break;
			default:
				list.Add("Unknown");
				break;
			}
		}
		string convertedStackCalculateMethodDebugString = GetConvertedStackCalculateMethodDebugString();
		string value = ((ConvertedBuffIds.Length != 0) ? $"，按{convertedStackCalculateMethodDebugString}层数以倍率{string.Join(",", ConvertedBuffRatios)}转换添加Buff{string.Join(",", ConvertedBuffIds)}" : string.Empty);
		string value2 = ((AttributeId != 0) ? $"，以万分之{RatePerTenThousand}比例提升属性{AttributeId}" : string.Empty);
		return $"根据{Distance / 100f:F1}m内的{string.Join("、", list)}的Buff{string.Join(",", BuffIds)}层数总和{value2}{value}";
	}

	private string GetConvertedStackCalculateMethodDebugString()
	{
		return ConvertedStackCalculateMethod switch
		{
			EAdjacentBuffConvertedStackCalculateMethod.Max => "最大值", 
			EAdjacentBuffConvertedStackCalculateMethod.Add => "加法", 
			_ => $"未知({ConvertedStackCalculateMethod})", 
		};
	}
}
