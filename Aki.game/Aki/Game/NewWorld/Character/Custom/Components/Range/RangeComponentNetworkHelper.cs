using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using CSharpScript.Game;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using Google.Protobuf;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Custom.Components.Range;

public class RangeComponentNetworkHelper
{
	private const string DEBUG_DETAIL_KEY = "RangeComponent";

	private const bool ENABLE_PLAYER_ACCESS_RANGE_LOG = true;

	private RangeComponent? Owner;

	private CancellationToken LifecycleToken;

	private readonly Dictionary<int, EntityHandle> EntitiesInRangeOnline = new Dictionary<int, EntityHandle>();

	private readonly HashSet<int> PlayerInRangeOnline = new HashSet<int>();

	private readonly Dictionary<long, bool> EntitiesInRangeOnlineNeedWait = new Dictionary<long, bool>();

	private bool NeedReqEntityAccessRange;

	private bool NeedReqPlayerAccessRange;

	private Entity? OwnerEntity
	{
		get
		{
			RangeComponent? owner = Owner;
			if (owner == null)
			{
				return null;
			}
			return ((EntityComponent)owner).Entity;
		}
	}

	private CreatureDataComponent? CreatureDataComp
	{
		get
		{
			Entity? ownerEntity = OwnerEntity;
			if (ownerEntity == null)
			{
				return null;
			}
			return ownerEntity.GetComponent<CreatureDataComponent>();
		}
	}

	public void Init(RangeComponent owner, bool needReqEntityAccessRange, bool needReqPlayerAccessRange, CancellationToken lifecycleToken)
	{
		Owner = owner;
		NeedReqEntityAccessRange = needReqEntityAccessRange;
		NeedReqPlayerAccessRange = needReqPlayerAccessRange;
		LifecycleToken = lifecycleToken;
		EntitiesInRangeOnline.Clear();
		PlayerInRangeOnline.Clear();
		EntitiesInRangeOnlineNeedWait.Clear();
	}

	public void Clear()
	{
		Owner = null;
		LifecycleToken = default;
		EntitiesInRangeOnline.Clear();
		PlayerInRangeOnline.Clear();
		EntitiesInRangeOnlineNeedWait.Clear();
		NeedReqEntityAccessRange = false;
		NeedReqPlayerAccessRange = false;
	}

	public IReadOnlyDictionary<int, EntityHandle> GetEntitiesInRangeOnline()
	{
		return EntitiesInRangeOnline;
	}

	public IReadOnlyCollection<int> GetPlayerInRangeOnline()
	{
		return PlayerInRangeOnline;
	}

	public void OnAddEntity(EntityHandle handle)
	{
		WorldEntity? entity = handle.Entity;
		long? num = ((entity == null) ? ((long?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.GetCreatureDataId());
		if (num.HasValue && num != 0 && EntitiesInRangeOnlineNeedWait.TryGetValue(num.Value, out var value))
		{
			UpdateEntitiesInRangeOnline(value, num.Value);
		}
	}

	public void UpdateEntitiesInRangeOnline(bool isEnter, long accessEntityCreatureDataId)
	{
		bool isEnter2 = isEnter;
		int num = 1;
		List<long> list = new List<long>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<long> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = accessEntityCreatureDataId;
		UpdateEntitiesInRangeOnline(isEnter2, list);
	}

	public void UpdateEntitiesInRangeOnline(bool isEnter, IList<long> accessEntityCreatureDataIds)
	{
		foreach (long accessEntityCreatureDataId in accessEntityCreatureDataIds)
		{
			EntitiesInRangeOnlineNeedWait.Remove(accessEntityCreatureDataId);
			EntityHandle entity = CreatureModel.Instance.GetEntity(accessEntityCreatureDataId);
			if (entity == null)
			{
				EntitiesInRangeOnlineNeedWait[accessEntityCreatureDataId] = isEnter;
				continue;
			}
			if (isEnter)
			{
				EntitiesInRangeOnline[entity.Id] = entity;
			}
			else
			{
				EntitiesInRangeOnline.Remove(entity.Id);
			}
			Owner?.HandleEntityInRangeOnlineUpdated(entity, isEnter);
		}
	}

	public void UpdatePlayerInRangeOnline(bool isEnter, int accessPlayerId)
	{
		UpdatePlayerInRangeOnline(isEnter, new int[1] { accessPlayerId });
	}

	public void UpdatePlayerInRangeOnline(bool isEnter, int[] accessPlayerIds)
	{
		foreach (int num in accessPlayerIds)
		{
			if (isEnter)
			{
				PlayerInRangeOnline.Add(num);
			}
			else
			{
				PlayerInRangeOnline.Remove(num);
			}
			Owner?.HandlePlayerInRangeOnlineUpdated(num, isEnter);
		}
	}

	public void RequestPlayerAccessRange(bool isEnter, EntityHandle accessPlayerEntity)
	{
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		if (!NeedReqPlayerAccessRange || CreatureDataComp == null)
		{
			return;
		}
		WorldEntity? entity = accessPlayerEntity.Entity;
		CreatureDataComponent creatureDataComponent = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		long? num = creatureDataComponent?.GetCreatureDataId();
		if (!num.HasValue)
		{
			return;
		}
		WorldEntity? entity2 = accessPlayerEntity.Entity;
		((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterActorComponent>() : null)?.ResetLocationCachedTime();
		WorldEntity? entity3 = accessPlayerEntity.Entity;
		CharacterMovementSyncComponent characterMovementSyncComponent = ((entity3 != null) ? ((Entity)entity3).GetComponent<CharacterMovementSyncComponent>() : null);
		if (characterMovementSyncComponent != null && characterMovementSyncComponent.GetEnableMovementSync())
		{
			characterMovementSyncComponent.CollectSampleAndSend(immediately: true);
		}
		WorldEntity? entity4 = accessPlayerEntity.Entity;
		BaseActorComponent baseActorComponent = ((entity4 != null) ? ((Entity)entity4).GetComponent<BaseActorComponent>() : null);
		AActor myRoleTriggerOrUndefined = RoleTriggerController.Instance.GetMyRoleTriggerOrUndefined();
		UCapsuleComponent myRoleCapsuleComponent = RoleTriggerController.Instance.GetMyRoleCapsuleComponent();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray12<(string, object)> buffer = default;
		buffer[0] = ("PbDataId", CreatureDataComp.GetPbDataId());
		buffer[1] = ("CreatureDataId", CreatureDataComp.GetCreatureDataId());
		buffer[2] = ("IsEnter", isEnter);
		buffer[3] = ("RangeCompTransformList", Owner?.GetRangeTransformDebugString());
		buffer[4] = ("OtherPbDataId", creatureDataComponent?.GetPbDataId());
		buffer[5] = ("OtherCreatureId", num);
		buffer[6] = ("OtherLocation", baseActorComponent?.ActorLocationProxy);
		buffer[7] = ("RoleTriggerTransform", (myRoleTriggerOrUndefined != null) ? new Nullable(myRoleTriggerOrUndefined.D_GetTransform()) : ((Nullable)null));
		buffer[8] = ("RoleTriggerCapsuleHalfHeight", (myRoleCapsuleComponent != null) ? new float?(myRoleCapsuleComponent.CapsuleHalfHeight) : ((float?)null));
		buffer[9] = ("RoleTriggerCapsuleRadius", (myRoleCapsuleComponent != null) ? new float?(myRoleCapsuleComponent.CapsuleRadius) : ((float?)null));
		buffer[10] = ("RoleTriggerCapsuleCollisionEnabled", (myRoleCapsuleComponent != null) ? new Nullable(((UPrimitiveComponent)myRoleCapsuleComponent).GetCollisionEnabled()) : ((Nullable)null));
		buffer[11] = ("RoleTriggerCapsuleCollisionProfileName", (myRoleCapsuleComponent != null) ? ((object)((UPrimitiveComponent)myRoleCapsuleComponent).GetCollisionProfileName()/*cast due to constrained. prefix*/).ToString() : null);
		instance.Info((ELogModule)74, (ELogAuthor)40, "[RangeComp] 本机玩家进出:(发起PlayerAccessRange)", (ReadOnlySpan<(string, object)>)buffer);
		PlayerAccessRangeRequest val = PlayerAccessRangeRequest.Create();
		val.RangeEntityId = CreatureDataComp.GetCreatureDataId();
		val.AccessRangeType = (AccessRangeType)(!isEnter);
		CancellationToken requestToken = LifecycleToken;
		Net.Instance.Call((ERequestMessageId)20505, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			if (!requestToken.IsCancellationRequested)
			{
				PlayerAccessRangeResponse val2 = (PlayerAccessRangeResponse)msg;
				if (val2 != null && (int)val2.ErrorCode == 0)
				{
					EntityHandle entity5 = CreatureModel.Instance.GetEntity(val2.RangeEntityId);
					TsBaseCharacter? baseCharacter = Global.BaseCharacter;
					object obj;
					if (baseCharacter == null)
					{
						obj = null;
					}
					else
					{
						CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
						obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
					}
					Entity val3 = (Entity)obj;
					if (entity5 != null && entity5.Valid)
					{
						WorldEntity? entity6 = entity5.Entity;
						if (entity6 != null && ((ObjectBase)entity6).Valid && val3 != null && ((ObjectBase)val3).Valid)
						{
							foreach (var (num3, errorCode) in val2.AccessRangeResult.AccessRangeResults)
							{
								RangeComponentMessageManager.Instance.EmitMessage((Entity)(object)entity5.Entity, val2.AccessRangeResult.AccessRangeType, (AccessRangeResultType)num3, val3, errorCode);
							}
						}
					}
				}
			}
		}), 0);
	}

	public void RequestEntityAccessRange(bool isEnter, EntityHandle accessEntityHandle)
	{
		RequestEntityAccessRange(isEnter, new _003C_003Ez__ReadOnlySingleElementList<EntityHandle>(accessEntityHandle));
	}

	public void RequestEntityAccessRange(bool isEnter, IReadOnlyList<EntityHandle>? accessEntityHandles)
	{
		if (!NeedReqEntityAccessRange || CreatureDataComp == null || accessEntityHandles == null || accessEntityHandles.Count == 0)
		{
			return;
		}
		List<long> list = new List<long>();
		foreach (EntityHandle accessEntityHandle in accessEntityHandles)
		{
			WorldEntity? entity = accessEntityHandle.Entity;
			CreatureDataComponent creatureDataComponent = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
			long? num = creatureDataComponent?.GetCreatureDataId();
			if ((num.HasValue && num.GetValueOrDefault() != 0L) || 1 == 0)
			{
				list.Add(num.Value);
				if (SundryModel.Instance.GetModuleDebugLevel("RangeComponent") > 0)
				{
					WorldEntity? entity2 = accessEntityHandle.Entity;
					BaseActorComponent baseActorComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray6<(string, object)> buffer = default;
					buffer[0] = ("PbDataId", CreatureDataComp.GetPbDataId());
					buffer[1] = ("CreatureDataId", CreatureDataComp.GetCreatureDataId());
					buffer[2] = ("IsEnter", isEnter);
					buffer[3] = ("OtherPbDataId", creatureDataComponent?.GetPbDataId());
					buffer[4] = ("OtherCreatureId", num);
					buffer[5] = ("OtherPos", baseActorComponent?.ActorLocationProxy);
					instance.Info((ELogModule)74, (ELogAuthor)40, "[RangeComp] 实体进出:(加入EntityAccessRange队列)", (ReadOnlySpan<(string, object)>)buffer);
				}
				WorldEntity? entity3 = accessEntityHandle.Entity;
				((entity3 != null) ? ((Entity)entity3).GetComponent<BaseActorComponent>() : null)?.ResetLocationCachedTime();
				WorldEntity? entity4 = accessEntityHandle.Entity;
				BaseMovementSyncComponent baseMovementSyncComponent = ((entity4 != null) ? ((Entity)entity4).GetComponent<BaseMovementSyncComponent>() : null);
				if (baseMovementSyncComponent != null && baseMovementSyncComponent.GetEnableMovementSync())
				{
					baseMovementSyncComponent.CollectSampleAndSend(immediately: true);
				}
			}
		}
		EntityAccessRangeRequest val = EntityAccessRangeRequest.Create();
		val.RangeEntityId = CreatureDataComp.GetCreatureDataId();
		val.AccessEntityIds.Add((IEnumerable<long>)list);
		val.AccessRangeType = (AccessRangeType)(!isEnter);
		CancellationToken requestToken = LifecycleToken;
		Net.Instance.Call((ERequestMessageId)22475, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			if (!requestToken.IsCancellationRequested)
			{
				EntityAccessRangeResponse val2 = (EntityAccessRangeResponse)msg;
				if (val2 != null && (int)val2.ErrorCode == 0)
				{
					EntityHandle entity5 = CreatureModel.Instance.GetEntity(val2.RangeEntityId);
					if (entity5 != null && entity5.Valid)
					{
						WorldEntity? entity6 = entity5.Entity;
						if (entity6 != null && ((ObjectBase)entity6).Valid)
						{
							foreach (AccessRangeResultMessage item in val2.EntitiesAccessRangeResult)
							{
								EntityHandle entity7 = CreatureModel.Instance.GetEntity(item.AccessEntityId);
								if (entity7 != null && entity7.Valid)
								{
									WorldEntity? entity8 = entity7.Entity;
									if (entity8 != null && ((ObjectBase)entity8).Valid)
									{
										foreach (var (num3, errorCode) in item.AccessRangeResults)
										{
											RangeComponentMessageManager.Instance.EmitMessage((Entity)(object)entity5.Entity, item.AccessRangeType, (AccessRangeResultType)num3, (Entity)(object)entity7.Entity, errorCode);
										}
									}
								}
							}
						}
					}
				}
			}
		}), 0);
	}

	public void RequestInitRange(IReadOnlyList<long> inRangeEntityIds, bool isPlayerInRange, Action<InitRangeResponse?>? callback = null)
	{
		if (CreatureDataComp == null)
		{
			callback?.Invoke(null);
			return;
		}
		InitRangeRequest val = InitRangeRequest.Create();
		val.RangeEntityId = CreatureDataComp.GetCreatureDataId();
		val.InRangeEntityIds.Add((IEnumerable<long>)inRangeEntityIds);
		val.IsPlayerInRange = isPlayerInRange;
		CancellationToken requestToken = LifecycleToken;
		Net.Instance.Call((ERequestMessageId)16207, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected Obj, but got Unknown
			if (!requestToken.IsCancellationRequested)
			{
				callback?.Invoke((InitRangeResponse)msg);
			}
		}), 0);
	}

	public void RequestInitRangeAndDispatch(IReadOnlyList<long> inRangeEntityIds, bool isPlayerInRange, Action onValidatedSuccess)
	{
		if (CreatureDataComp == null || OwnerEntity == null)
		{
			return;
		}
		Entity requestOwner = OwnerEntity;
		long creatureDataId = CreatureDataComp.GetCreatureDataId();
		int pbDataId = CreatureDataComp.GetPbDataId();
		int playerId = CreatureDataComp.GetPlayerId();
		RequestInitRange(inRangeEntityIds, isPlayerInRange, (InitRangeResponse? response) =>
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			if (response == null || (int)response.ErrorCode != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("CreatureDataId", creatureDataId);
				buffer[1] = ("PbDataId", pbDataId);
				buffer[2] = ("PlayerId", playerId);
				buffer[3] = ("ErrorCode", (response != null) ? new Nullable(response.ErrorCode) : ((Nullable)null));
				instance.Error((ELogModule)74, (ELogAuthor)40, "[RangeComponent] ReqInitRange出错", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				long rangeEntityId = response.RangeEntityId;
				EntityHandle entity = CreatureModel.Instance.GetEntity(rangeEntityId);
				CreatureDataComponent component = requestOwner.GetComponent<CreatureDataComponent>();
				if (creatureDataId == rangeEntityId && entity != null && entity.Valid)
				{
					WorldEntity? entity2 = entity.Entity;
					if (entity2 != null && ((ObjectBase)entity2).Valid && (component == null || !component.GetRemoveState()) && ((ObjectBase)requestOwner).Id == entity.Id)
					{
						onValidatedSuccess();
						DispatchInitRangeResults(entity, response);
						return;
					}
				}
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("CreatureDataId", creatureDataId);
				buffer2[1] = ("PbDataId", pbDataId);
				buffer2[2] = ("PlayerId", playerId);
				instance2.Warn((ELogModule)74, (ELogAuthor)40, "[RangeComponent] ReqInitRange服务器返回时，范围实体已销毁", (ReadOnlySpan<(string, object)>)buffer2);
			}
		});
	}

	private static void DispatchInitRangeResults(EntityHandle handle, InitRangeResponse response)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		Entity val = (Entity)obj;
		int key;
		ErrorCode value;
		if (val != null && ((ObjectBase)val).Valid)
		{
			foreach (KeyValuePair<int, ErrorCode> accessRangeResult in response.PlayerAccessRangeResult.AccessRangeResults)
			{
				accessRangeResult.Deconstruct(out key, out value);
				int num = key;
				ErrorCode errorCode = value;
				RangeComponentMessageManager.Instance.EmitMessage((Entity)(object)handle.Entity, response.PlayerAccessRangeResult.AccessRangeType, (AccessRangeResultType)num, val, errorCode);
			}
		}
		foreach (AccessRangeResultMessage item in response.EntitiesAccessRangeResult)
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(item.AccessEntityId);
			if (entity == null || !entity.Valid)
			{
				continue;
			}
			WorldEntity? entity2 = entity.Entity;
			if (entity2 == null || !((ObjectBase)entity2).Valid)
			{
				continue;
			}
			foreach (KeyValuePair<int, ErrorCode> accessRangeResult2 in item.AccessRangeResults)
			{
				accessRangeResult2.Deconstruct(out key, out value);
				int num2 = key;
				ErrorCode errorCode2 = value;
				RangeComponentMessageManager.Instance.EmitMessage((Entity)(object)handle.Entity, item.AccessRangeType, (AccessRangeResultType)num2, (Entity)(object)entity.Entity, errorCode2);
			}
		}
	}
}
