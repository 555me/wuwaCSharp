using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.KuroSimpleCombat;

public class KscEntityHandle
{
	public AKSC_Entity? KscEntity;

	public long CreatureDataId;

	private readonly Dictionary<EKSC_AttrType, int> ServerAttributeMap = new Dictionary<EKSC_AttrType, int>();

	public bool Valid
	{
		get
		{
			AKSC_Entity? kscEntity = KscEntity;
			if (kscEntity == null)
			{
				return false;
			}
			return ((UnrealObject)kscEntity).IsValid();
		}
	}

	public KscEntityHandle(AKSC_Entity? kscEntity, long creatureDataId = 0L)
	{
		KscEntity = kscEntity;
		CreatureDataId = creatureDataId;
	}

	public void SetKscEntity(AKSC_Entity kscEntity)
	{
		KscEntity = kscEntity;
	}

	public void SetCreatureDataId(int creatureDataId)
	{
		CreatureDataId = creatureDataId;
	}

	public void SetAttr(EKSC_AttrType attrType, int attrValue)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ServerAttributeMap[attrType] = attrValue;
	}

	public void ApplyAttrDelta(Dictionary<int, int>? newAttributes)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Invalid comparison between Unknown and I4
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		if (KscEntity == null || newAttributes == null || newAttributes.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, int> newAttribute in newAttributes)
		{
			EKSC_AttrType val = (EKSC_AttrType)(byte)newAttribute.Key;
			int value = newAttribute.Value;
			if ((int)val == 3)
			{
				continue;
			}
			int num = (ServerAttributeMap.TryGetValue(val, out var value2) ? value2 : 0);
			if (num == value)
			{
				continue;
			}
			ServerAttributeMap[val] = value;
			int num2 = value - num;
			KscEntity.AddAttr(val, num2);
			if ((int)val == 2)
			{
				UKSC_SkillComp skillComp = KscEntity.GetSkillComp();
				object obj;
				if (skillComp == null)
				{
					obj = null;
				}
				else
				{
					UKSC_AttrSet attrSet_ = skillComp.AttrSet_;
					obj = ((attrSet_ != null) ? attrSet_.Attrs_ : null);
				}
				TMap<EKSC_AttrType, int> val2 = (TMap<EKSC_AttrType, int>)obj;
				if (val2 != null)
				{
					int valueOrDefault = ((IReadOnlyDictionary<EKSC_AttrType, int>)val2).GetValueOrDefault((EKSC_AttrType)2, 0);
					int valueOrDefault2 = ((IReadOnlyDictionary<EKSC_AttrType, int>)val2).GetValueOrDefault((EKSC_AttrType)3, 0);
					int num3 = ((num2 > 0) ? Math.Min(valueOrDefault, valueOrDefault2 + num2) : Math.Min(valueOrDefault, valueOrDefault2));
					KscEntity.SetAttr((EKSC_AttrType)3, num3);
				}
				else
				{
					UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("entityId", KscEntity.EntityId_);
					ref(string, object) reference = ref buffer[1];
					UKSC_DA_Entity daEntity_ = KscEntity.DaEntity_;
					reference = ("EntityFaction", (object)(EKSC_Faction)((daEntity_ != null) ? ((int)daEntity_.Default_Faction) : 0));
					KscLog.Error(KscLog.EModule.Attr, (ELogAuthor)21, (UObject?)(object)kscWorld, "最大生命值没有下发", buffer);
				}
			}
		}
	}

	private bool ShouldSync()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (CreatureDataId == 0L)
		{
			return false;
		}
		EntityHandle entityHandle = CreatureModel.Instance?.GetEntity(CreatureDataId);
		if (entityHandle == null || entityHandle.Entity == null || !Valid)
		{
			return false;
		}
		AActor? obj = ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>()?.Owner;
		if (!((obj != null) ? new Nullable(obj.D_GetTransform()) : ((Nullable)null)).HasValue)
		{
			return false;
		}
		return true;
	}

	public void SyncEntityLocation()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (ShouldSync())
		{
			FTransformDouble val = ((Entity)CreatureModel.Instance.GetEntity(CreatureDataId).Entity).GetComponent<BaseActorComponent>().Owner.D_GetTransform();
			KscEntity.SetTransformByWorld(ref val);
		}
	}
}
