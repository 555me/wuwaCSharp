using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Effect.BluePrint.BP_FX_Common;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

namespace CSharpScript.Game.Module.Scan;

internal class ScanData : IStaticVariableResetter
{
	private static int Uid;

	private static readonly int scanCharacterTag;

	public int Id;

	public float MaxScanDistance;

	public BP_Fx_Scanning_C? ScanningEffectActor;

	public float CurElapsedTime;

	public float CurScanRadius;

	public readonly float ScanEndTime = 1.6f;

	public readonly float ScanRadiusSpace = 200f;

	public bool HasTarget;

	public HashSet<Entity> NearbyCharacterEntities = new HashSet<Entity>();

	private readonly List<NearbyEntityInfo> NearbyEntitiesMap = new List<NearbyEntityInfo>();

	public Queue<NearbyEntityInfo> NearbyEntityQueue = new Queue<NearbyEntityInfo>(4);

	static ScanData()
	{
		Uid = 0;
		scanCharacterTag = GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.扫描感应中"];
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Uid = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		Uid = 0;
	}

	public ScanData(float scanMaxDistance, float scanInteractionEffectMaxDistance)
	{
		Id = Uid++;
		MaxScanDistance = Math.Max(scanMaxDistance, scanInteractionEffectMaxDistance);
	}

	public void EndScan()
	{
		foreach (Entity nearbyCharacterEntity in NearbyCharacterEntities)
		{
			BaseTagComponent component = nearbyCharacterEntity.GetComponent<BaseTagComponent>();
			if (component != null && component.HasTag(scanCharacterTag))
			{
				component.RemoveTag(scanCharacterTag);
			}
		}
		LevelGamePlayController.Instance.HandleClearAllScanEffect();
		ActorSystem.Instance.Put("ScanData.EndScan", (AActor)(object)ScanningEffectActor, (TClearFunction)null);
		ScanningEffectActor = null;
		NearbyEntityQueue.Clear();
		NearbyEntitiesMap.Clear();
		NearbyCharacterEntities.Clear();
	}

	public void FindNearbyEntities()
	{
		List<EntityHandle> list = new List<EntityHandle>();
		CreatureModel.Instance.GetEntitiesInRange(MaxScanDistance, (EEntityTypeQuery)511, list);
		if (list.Count == 0)
		{
			return;
		}
		HasTarget = true;
		WorldEntity? entity = SceneTeamModel.Instance.GetCurrentEntity.Entity;
		BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		if (baseActorComponent == null)
		{
			Log.Instance.Warn((ELogModule)109, (ELogAuthor)32, "ScanController.FindNearbyEntities:当前角色组件为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (EntityHandle item in list)
		{
			if (item.Valid && item.Entity != null)
			{
				WorldEntity entity2 = item.Entity;
				double distance = Vector.Distance(((Entity)entity2).GetComponent<BaseActorComponent>().ActorLocationProxy, baseActorComponent.ActorLocationProxy);
				NearbyEntitiesMap.Add(new NearbyEntityInfo((Entity)(object)entity2, distance));
			}
		}
		NearbyEntitiesMap.Sort((NearbyEntityInfo a, NearbyEntityInfo b) => a.Distance.CompareTo(b.Distance));
		foreach (NearbyEntityInfo item2 in NearbyEntitiesMap)
		{
			NearbyEntityQueue.Push(item2);
		}
	}

	public bool IsScanComplete()
	{
		return CurScanRadius >= MaxScanDistance;
	}

	public bool UpdateScanRadius(float timeDilation)
	{
		CurElapsedTime += timeDilation;
		float num = UKismetMathLibrary.FInterpTo(0f, MaxScanDistance, CurElapsedTime, 1f / ScanEndTime);
		if (num == MaxScanDistance)
		{
			CurScanRadius = num;
			return true;
		}
		if (num < CurScanRadius + ScanRadiusSpace && CurScanRadius < MaxScanDistance)
		{
			return false;
		}
		CurScanRadius = num;
		return true;
	}

	private bool IsReadyToProcessEntity(NearbyEntityInfo? nearbyEntityInfo)
	{
		if (nearbyEntityInfo == null)
		{
			return false;
		}
		return nearbyEntityInfo.Distance <= (double)CurScanRadius;
	}

	private void AddScanTagToEntity(Entity entity)
	{
		if (entity.GetComponent<CharacterActorComponent>() != null && entity.GetComponent<CreatureDataComponent>()?.GetEntityCamp() != ECamp.Player)
		{
			NearbyCharacterEntities.Add(entity);
			entity.GetComponent<BaseTagComponent>()?.AddTag(scanCharacterTag);
		}
	}

	public void ProcessNearbyEntities()
	{
		while (NearbyEntityQueue.Size > 0)
		{
			NearbyEntityInfo front = NearbyEntityQueue.Front;
			if (IsReadyToProcessEntity(front))
			{
				NearbyEntityQueue.Pop();
				Entity val = front?.Entity;
				if (val != null && ((ObjectBase)val).Valid)
				{
					LevelGamePlayController.Instance.HandleScanEntityResponse(val);
					AddScanTagToEntity(val);
				}
				continue;
			}
			break;
		}
	}
}
