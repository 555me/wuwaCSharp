using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class PeriodAddBuffToAdjacentEntity(RequireAndLimits requireAndLimits) : PeriodExecution(requireAndLimits)
{
	private float Distance;

	private EAuraTargetFilter[] CampFilter = Array.Empty<EAuraTargetFilter>();

	private long[] BuffIds = Array.Empty<long>();

	private bool HasWarned;

	private readonly List<EntityHandle> EntityHandleList = new List<EntityHandle>();

	private string BuffReason = string.Empty;

	private bool NeedInstigator;

	private bool TransferStackCount;

	private bool CheckBeforeAdd;

	private bool RemoveBuffOnLeave;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length < 2)
		{
			return;
		}
		Distance = float.Parse(extraEffectParameters_[0]);
		string[] array = extraEffectParameters_[1].Split('#');
		BuffIds = new long[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			BuffIds[i] = long.Parse(array[i].Trim());
		}
		if (extraEffectParameters_.Length > 2 && !string.IsNullOrEmpty(extraEffectParameters_[2]))
		{
			string[] array2 = extraEffectParameters_[2].Split('#');
			CampFilter = new EAuraTargetFilter[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				CampFilter[j] = (EAuraTargetFilter)int.Parse(array2[j].Trim());
			}
		}
		else
		{
			CampFilter = new EAuraTargetFilter[2]
			{
				EAuraTargetFilter.Instigator,
				EAuraTargetFilter.AllyOfInstigator
			};
		}
		TransferStackCount = extraEffectParameters_.Length > 3 && int.Parse(extraEffectParameters_[3]) == 1;
		CheckBeforeAdd = extraEffectParameters_.Length > 4 && int.Parse(extraEffectParameters_[4]) == 1;
		RemoveBuffOnLeave = extraEffectParameters_.Length > 5 && int.Parse(extraEffectParameters_[5]) == 1;
		NeedInstigator = false;
		for (int k = 0; k < CampFilter.Length; k++)
		{
			EAuraTargetFilter eAuraTargetFilter = CampFilter[k];
			if (eAuraTargetFilter == EAuraTargetFilter.Instigator || eAuraTargetFilter == EAuraTargetFilter.EnemyOfInstigator || eAuraTargetFilter == EAuraTargetFilter.AllyOfInstigator)
			{
				NeedInstigator = true;
				break;
			}
		}
		BuffReason = $"Buff{BuffId}的光环额外效果导致的共享添加";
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
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		Entity ownerEntity = OwnerEntity;
		Vector val = ((ownerEntity == null) ? null : ownerEntity.GetComponent<BaseActorComponent>()?.ActorLocationProxy);
		CreatureDataComponent creatureDataComponent = ((ownerEntity != null) ? ownerEntity.GetComponent<CreatureDataComponent>() : null);
		if (val == null || creatureDataComponent == null)
		{
			return null;
		}
		if (ownerEntity == null)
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
				instance.Warn(CombatLog.EDebugModule.Buff, ownerEntity, "光环效果指定了施加者阵营判断，但施加者不合法", buffer);
				HasWarned = true;
			}
			return null;
		}
		ECamp? instigatorCamp = creatureDataComponent2?.GetEntityCamp();
		CreatureModel.Instance.GetEntitiesInRangeWithLocation(val, Distance, (EEntityTypeQuery)496, EntityHandleList);
		List<BaseBuffComponent> list = new List<BaseBuffComponent>();
		ECamp entityCamp = creatureDataComponent.GetEntityCamp();
		long? num = Buff?.InstigatorId;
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
			if (flag)
			{
				list.Add(component2);
			}
		}
		if (RemoveBuffOnLeave)
		{
			HashSet<int> orCreateExecutionState = ((ActiveBuffInternal)Buff).GetOrCreateExecutionState(Index);
			HashSet<int> hashSet = new HashSet<int>();
			foreach (BaseBuffComponent item in list)
			{
				int? num2 = ((ObjectBase)(item.GetEntity()?)).Id;
				if (num2.HasValue)
				{
					hashSet.Add(num2.Value);
				}
			}
			List<int> list2 = new List<int>();
			foreach (int item2 in orCreateExecutionState)
			{
				if (!hashSet.Contains(item2))
				{
					list2.Add(item2);
				}
			}
			foreach (int item3 in list2)
			{
				EntityHandle? handle = CharacterModel.Instance.GetHandle(item3);
				object obj;
				if (handle == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity2 = handle.Entity;
					obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterBuffComponent>() : null);
				}
				CharacterBuffComponent characterBuffComponent = (CharacterBuffComponent)obj;
				if (characterBuffComponent == null)
				{
					continue;
				}
				long[] buffIds = BuffIds;
				foreach (long buffId in buffIds)
				{
					BaseBuffComponent? buffApplyTarget = characterBuffComponent.GetBuffApplyTarget(buffId, num.GetValueOrDefault());
					if (buffApplyTarget != null && ((EntityComponent)buffApplyTarget).Valid)
					{
						characterBuffComponent.RemoveBuff(buffId, -1, $"Buff{BuffId}光环效果：实体离开范围，移除buff");
					}
				}
			}
			orCreateExecutionState.Clear();
			foreach (int item4 in hashSet)
			{
				orCreateExecutionState.Add(item4);
			}
		}
		int? stackCount = ((!TransferStackCount) ? ((int?)null) : Buff?.StackCount);
		foreach (BaseBuffComponent item5 in list)
		{
			long[] buffIds = BuffIds;
			foreach (long buffId2 in buffIds)
			{
				BaseBuffComponent buffApplyTarget2 = item5.GetBuffApplyTarget(buffId2, num.GetValueOrDefault());
				if (buffApplyTarget2 != null && (!CheckBeforeAdd || !buffApplyTarget2.HasBuff(buffId2)))
				{
					item5.AddIterativeBuff(buffId2, Buff, stackCount, isIterable: false, BuffReason);
				}
			}
		}
		return null;
	}

	public override void OnBuffRemovedCallback(ActiveBuffInternal buff)
	{
		ClearAuraBuffsOnLeave(buff);
	}

	public override void OnBuffActiveChangedCallback(ActiveBuffInternal buff, bool isActive)
	{
		if (!isActive)
		{
			ClearAuraBuffsOnLeave(buff);
		}
	}

	private void ClearAuraBuffsOnLeave(ActiveBuffInternal buff)
	{
		if (!RemoveBuffOnLeave)
		{
			return;
		}
		HashSet<int> orCreateExecutionState = buff.GetOrCreateExecutionState(Index);
		if (orCreateExecutionState.Count == 0)
		{
			return;
		}
		long? instigatorId = buff.InstigatorId;
		foreach (int item in orCreateExecutionState)
		{
			EntityHandle? handle = CharacterModel.Instance.GetHandle(item);
			object obj;
			if (handle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = handle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null);
			}
			CharacterBuffComponent characterBuffComponent = (CharacterBuffComponent)obj;
			if (characterBuffComponent == null)
			{
				continue;
			}
			long[] buffIds = BuffIds;
			foreach (long buffId in buffIds)
			{
				BaseBuffComponent? buffApplyTarget = characterBuffComponent.GetBuffApplyTarget(buffId, instigatorId.GetValueOrDefault());
				if (buffApplyTarget != null && ((EntityComponent)buffApplyTarget).Valid)
				{
					characterBuffComponent.RemoveBuff(buffId, -1, $"Buff{BuffId}光环效果：光环buff被移除或失活，清除所有受影响实体的buff");
				}
			}
		}
		orCreateExecutionState.Clear();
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
		string value = (TransferStackCount ? "（传递层数）" : string.Empty);
		string value2 = (CheckBeforeAdd ? "（不重复添加）" : string.Empty);
		string value3 = (RemoveBuffOnLeave ? "（离开移除）" : string.Empty);
		return $"为{Distance / 100f:F1}m内的{string.Join("、", list)}附加Buff{string.Join(",", BuffIds)}{value}{value2}{value3}";
	}
}
