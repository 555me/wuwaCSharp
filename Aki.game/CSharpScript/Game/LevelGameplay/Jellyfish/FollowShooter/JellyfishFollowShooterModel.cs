using System;
using System.Collections.Generic;
using Aki.Protocol.Summon;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Jellyfish;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Jellyfish.FollowShooter;

[Model(0)]
public class JellyfishFollowShooterModel : ModelBase
{
	private int? CurrentInteractingPointId;

	private int? InteractingFollowShooterEntityId;

	private EntityHandle? InteractTargetRemoveListenerHandle;

	private readonly List<int> ActiveLightEntityIds = new List<int>();

	private readonly Dictionary<int, float> ActiveLightRadiusMap = new Dictionary<int, float>();

	private bool IsInLeave;

	private readonly Dictionary<int, HashSet<EJellyfishFollowShooterAbilityType>> JellyfishFollowShooterAbilityMap = new Dictionary<int, HashSet<EJellyfishFollowShooterAbilityType>>();

	private static JellyfishFollowShooterModel? _Instance;

	public int LightMpcLoadResourceId { get; set; } = -1;

	public UMaterialParameterCollection? LightMpc { get; set; }

	public int? LightOwnerEntityId { get; set; }

	public bool IsLightRadiusGmOverride { get; set; }

	public float GmLightRadius { get; set; } = 500f;

	public bool IsInteractPointLeaveInProgress => IsInLeave;

	public static JellyfishFollowShooterModel Instance => _Instance;

	public void SetCurrentInteractingPoint(int followShooterEntityId, int? pointId)
	{
		CurrentInteractingPointId = pointId;
		InteractingFollowShooterEntityId = ((!pointId.HasValue) ? ((int?)null) : new int?(followShooterEntityId));
	}

	public int? GetCurrentInteractingPointId()
	{
		return CurrentInteractingPointId;
	}

	public int? GetInteractingFollowShooterEntityId()
	{
		return InteractingFollowShooterEntityId;
	}

	public void ClearCurrentInteractingPoint()
	{
		CurrentInteractingPointId = null;
		InteractingFollowShooterEntityId = null;
	}

	public void SetInteractTargetRemoveListener(EntityHandle targetHandle)
	{
		InteractTargetRemoveListenerHandle = targetHandle;
	}

	public EntityHandle? GetInteractTargetRemoveListenerHandle()
	{
		return InteractTargetRemoveListenerHandle;
	}

	public void ClearInteractTargetRemoveListener()
	{
		InteractTargetRemoveListenerHandle = null;
	}

	public void AddActiveLightEntity(int entityId, float radius)
	{
		ActiveLightEntityIds.Remove(entityId);
		ActiveLightEntityIds.Add(entityId);
		ActiveLightRadiusMap[entityId] = radius;
	}

	public void RemoveActiveLightEntity(int entityId)
	{
		ActiveLightEntityIds.Remove(entityId);
		ActiveLightRadiusMap.Remove(entityId);
	}

	public int? GetLastActiveLightEntityId()
	{
		if (ActiveLightEntityIds.Count == 0)
		{
			return null;
		}
		List<int> activeLightEntityIds = ActiveLightEntityIds;
		return activeLightEntityIds[activeLightEntityIds.Count - 1];
	}

	public float GetActiveLightRadius(int entityId)
	{
		return ActiveLightRadiusMap.GetValueOrDefault(entityId, 500f);
	}

	public void ClearLightState()
	{
		ActiveLightEntityIds.Clear();
		ActiveLightRadiusMap.Clear();
		LightMpcLoadResourceId = -1;
		LightMpc = null;
		LightOwnerEntityId = null;
		IsLightRadiusGmOverride = false;
		GmLightRadius = 500f;
	}

	public void SetJellyfishFollowShooterAbility(int followShooterId, RepeatedField<FollowShooterAbilityValue> abilityList)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		HashSet<EJellyfishFollowShooterAbilityType> hashSet = new HashSet<EJellyfishFollowShooterAbilityType>();
		foreach (FollowShooterAbilityValue ability in abilityList)
		{
			if ((int)ability == 0)
			{
				hashSet.Add(EJellyfishFollowShooterAbilityType.JellyfishLightEmitting);
			}
		}
		JellyfishFollowShooterAbilityMap[followShooterId] = hashSet;
		EntityHandle playerFollowShooter = FollowUtils.GetPlayerFollowShooter(CreatureModel.Instance.GetPlayerId());
		if (playerFollowShooter?.Entity != null && ((Entity)playerFollowShooter.Entity).GetComponent<CreatureDataComponent>()?.SummonCfgId == followShooterId)
		{
			EventSystem.Instance.EmitWithTarget(playerFollowShooter, EEventName.JellyfishFollowShooterAbilityChanged);
		}
	}

	public HashSet<EJellyfishFollowShooterAbilityType> GetAbilitySetBySummonId(int entityId)
	{
		return JellyfishFollowShooterAbilityMap.GetValueOrDefault(entityId) ?? new HashSet<EJellyfishFollowShooterAbilityType>();
	}

	public void SetIsInLeave(bool isInLeave)
	{
		IsInLeave = isInLeave;
	}

	protected override bool OnClear()
	{
		IsInLeave = false;
		ClearCurrentInteractingPoint();
		ClearInteractTargetRemoveListener();
		ClearLightState();
		JellyfishFollowShooterAbilityMap.Clear();
		return true;
	}

	public static JellyfishFollowShooterModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new JellyfishFollowShooterModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static JellyfishFollowShooterModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
