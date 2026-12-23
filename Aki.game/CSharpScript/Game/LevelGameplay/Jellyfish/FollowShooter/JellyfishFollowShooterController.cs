using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteractExplore;
using Aki.Game.NewWorld.Player.Component;
using Aki.Protocol;
using Aki.Protocol.Summon;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.SceneInteractThrowFollowShooter;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Jellyfish;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Jellyfish.FollowShooter;

[Controller(0)]
public class JellyfishFollowShooterController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestInteractPointEvent_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FollowShooterInteractPointEventType eventType;

		public JellyfishFollowShooterController _003C_003E4__this;

		public long creatureDataId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					FollowShooterInteractPointEventType eventType = this.eventType;
					JellyfishFollowShooterController jellyfishFollowShooterController = _003C_003E4__this;
					FollowShooterInteractPointRequest val = FollowShooterInteractPointRequest.Create();
					val.EntityId = creatureDataId;
					val.Type = eventType;
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					Net.Instance.Call((ERequestMessageId)18010, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Expected Obj, but got Unknown
						//IL_0018: Unknown result type (might be due to invalid IL or missing references)
						//IL_0023: Unknown result type (might be due to invalid IL or missing references)
						//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
						//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
						//IL_00af: Unknown result type (might be due to invalid IL or missing references)
						//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
						//IL_00b8: Invalid comparison between Unknown and I4
						//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
						FollowShooterInteractPointResponse val3 = (FollowShooterInteractPointResponse)msg;
						if (val3 == null)
						{
							customPromise.SetResult(false);
						}
						else if ((int)val3.Code != 0)
						{
							if ((int)eventType == 0)
							{
								jellyfishFollowShooterController.PendingMoveToTargetPoint = null;
								int? interactingFollowShooterEntityId = JellyfishFollowShooterModel.Instance.GetInteractingFollowShooterEntityId();
								object obj;
								if (interactingFollowShooterEntityId.HasValue)
								{
									int valueOrDefault = interactingFollowShooterEntityId.GetValueOrDefault();
									obj = EntitySystem.Instance.Get(valueOrDefault);
								}
								else
								{
									obj = null;
								}
								Entity val4 = (Entity)obj;
								if (val4 != null && ((ObjectBase)val4).Valid)
								{
									jellyfishFollowShooterController.StartBackToPlayer(val4);
								}
								else
								{
									jellyfishFollowShooterController.StopListenInteractTargetRemoved();
									jellyfishFollowShooterController.ClearCurrentInteractingPoint();
								}
								JellyfishFollowShooterModel.Instance.SetIsInLeave(isInLeave: false);
							}
							ErrorCode code = val3.Code;
							if (code - 3300061 > 3)
							{
								ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Code, (EResponseMessageId)19675);
							}
							customPromise.SetResult(false);
						}
						else
						{
							customPromise.SetResult(true);
						}
					}), 0);
					val2 = customPromise.Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestInteractPointEvent_003Ed__32>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private bool IsInRequest;

	private ThrowFollowShooterInteractPoint? PendingMoveToTargetPoint;

	private bool IsClearInteractData;

	private static JellyfishFollowShooterController? _Instance;

	public static JellyfishFollowShooterController Instance => _Instance;

	protected override bool OnInit()
	{
		OnRegisterNetMessage();
		return true;
	}

	protected override bool OnClear()
	{
		PendingMoveToTargetPoint = null;
		IsClearInteractData = false;
		IsInRequest = false;
		StopListenInteractTargetRemoved();
		ClearLightMpc();
		OnUnregisterNetMessage();
		return true;
	}

	private void OnRegisterNetMessage()
	{
		Net.Instance.Register((ENotifyMessageId)17361, (Action<IMessage, CallbackStatus>)FollowShooterAbilityNotify);
		Net.Instance.Register((ENotifyMessageId)29844, (Action<IMessage, CallbackStatus>)FollowShooterLeisureInteractNotify);
		Net.Instance.Register((ENotifyMessageId)18282, (Action<IMessage, CallbackStatus>)FollowShooterInteractPointLeaveNotify);
	}

	private void OnUnregisterNetMessage()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17361);
		Net.Instance.UnRegister((ENotifyMessageId)29844);
		Net.Instance.UnRegister((ENotifyMessageId)18282);
	}

	private void FollowShooterAbilityNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (FollowShooterAbilityData datum in ((FollowShooterAbilityNotify)msg).Data)
		{
			int followShooterId = datum.FollowShooterId;
			RepeatedField<FollowShooterAbilityValue> abilityValues = datum.AbilityValues;
			JellyfishFollowShooterModel.Instance.SetJellyfishFollowShooterAbility(followShooterId, abilityValues);
		}
	}

	private void FollowShooterLeisureInteractNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		FollowShooterLeisureInteractNotify val = (FollowShooterLeisureInteractNotify)msg;
		EntityHandle followShooter = GetFollowShooter(val.FollowShooterId);
		if (followShooter?.Entity != null && (int)val.InteractType == 0)
		{
			Log.Instance.Info((ELogModule)48, (ELogAuthor)10, "[JellyfishFollowShooterController] 收到服务端返回通知", new ReadOnlySpan<(string, object)>(("FollowShooterId", (object)val.FollowShooterId)));
			StartBackToPlayer((Entity)(object)followShooter.Entity);
		}
	}

	private void FollowShooterInteractPointLeaveNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Invalid comparison between Unknown and I4
		FollowShooterInteractPointLeaveNotify val = (FollowShooterInteractPointLeaveNotify)msg;
		EntityHandle playerFollowShooter = FollowUtils.GetPlayerFollowShooter(CreatureModel.Instance.GetPlayerId());
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("NotifyFollowShooterEntityId", (val != null) ? new long?(val.FollowShooterEntityId) : ((long?)null));
		buffer[1] = ("NotifyState", (val != null) ? new Nullable(val.State) : ((Nullable)null));
		buffer[2] = ("CurrentEntityId", playerFollowShooter?.Id);
		buffer[3] = ("CurrentCreatureDataId", playerFollowShooter?.CreatureDataId);
		buffer[4] = ("InteractingFollowShooterEntityId", JellyfishFollowShooterModel.Instance.GetInteractingFollowShooterEntityId());
		instance.Info((ELogModule)48, (ELogAuthor)10, "[JellyfishFollowShooterController] 收到离开通知，检查水母实体与交互点占用", (ReadOnlySpan<(string, object)>)buffer);
		if (val == null || playerFollowShooter?.Entity == null || !playerFollowShooter.Valid || playerFollowShooter.CreatureDataId != val.FollowShooterEntityId)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("CurrentCreatureDataId", playerFollowShooter?.CreatureDataId != ((val != null) ? new long?(val.FollowShooterEntityId) : ((long?)null)));
			buffer2[1] = ("NotifyCreatureDataId", (val != null) ? val.FollowShooterEntityId : 0);
			instance2.Info((ELogModule)48, (ELogAuthor)10, "[JellyfishFollowShooterController] 离开通知被拦截，未执行ResetInteractData", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else if ((int)val.State == 0)
		{
			JellyfishFollowShooterModel.Instance.SetIsInLeave(isInLeave: true);
		}
		else if ((int)val.State == 1)
		{
			JellyfishFollowShooterModel.Instance.SetIsInLeave(isInLeave: false);
			ResetInteractData((Entity)(object)playerFollowShooter.Entity);
			Log.Instance.Info((ELogModule)48, (ELogAuthor)10, "[JellyfishFollowShooterController] 离开完成通知已执行ResetInteractData", new ReadOnlySpan<(string, object)>(("EntityId", (object)playerFollowShooter.Id)));
			ThrowFollowShooterInteractPoint pendingMoveToTargetPoint = PendingMoveToTargetPoint;
			if (pendingMoveToTargetPoint != null)
			{
				PendingMoveToTargetPoint = null;
				StartMoveToTargetPoint((Entity)(object)playerFollowShooter.Entity, pendingMoveToTargetPoint);
			}
		}
	}

	public bool HasBestInteractPoint()
	{
		if (JellyfishFollowShooterModel.Instance.IsInteractPointLeaveInProgress)
		{
			return false;
		}
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(PlayerInfoModel.Instance.GetId().Value);
		BaseTagComponent baseTagComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent == null)
		{
			return false;
		}
		if (!baseTagComponent.HasTag(JellyfishFollowDefine.MOVE_TAG_ID))
		{
			return baseTagComponent.HasTag(JellyfishFollowDefine.CUSTOM_INTERACT_TAG_ID);
		}
		return true;
	}

	public int? GetBestInteractTagId()
	{
		if (!HasBestInteractPoint())
		{
			return null;
		}
		if (!(GetBestInteractPoint() is ISceneInteractTag sceneInteractTag))
		{
			return null;
		}
		return sceneInteractTag.GetInteractTagId();
	}

	public bool HandleJellyfishActionPress(Entity followShooterEntity)
	{
		if (JellyfishFollowShooterModel.Instance.IsInteractPointLeaveInProgress)
		{
			return false;
		}
		WorldEntity playerEntity = FormationDataController.Instance.GetPlayerEntity(PlayerInfoModel.Instance.GetId().Value);
		BaseTagComponent baseTagComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent == null)
		{
			return false;
		}
		if (baseTagComponent.HasTag(JellyfishFollowDefine.MOVE_TAG_ID))
		{
			return TryStartMoveToTargetPoint(followShooterEntity);
		}
		if (baseTagComponent.HasTag(JellyfishFollowDefine.CUSTOM_INTERACT_TAG_ID))
		{
			return TryRequestCustomExploreInteractAction(((ObjectBase)playerEntity).Id);
		}
		return false;
	}

	public bool TryStartMoveToTargetPoint(Entity followShooterEntity, bool moveToTargetPoint = true)
	{
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		bool isInteractPointLeaveInProgress = JellyfishFollowShooterModel.Instance.IsInteractPointLeaveInProgress;
		if (IsInRequest | isInteractPointLeaveInProgress)
		{
			if (!moveToTargetPoint)
			{
				PendingMoveToTargetPoint = null;
			}
			return false;
		}
		if (BlackboardController.Instance.GetBooleanValueByEntity(((ObjectBase)followShooterEntity).Id, "IsInMoving") == true)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)followShooterEntity).Id);
			buffer[1] = ("moveToTargetPoint", moveToTargetPoint);
			instance.Info((ELogModule)48, (ELogAuthor)10, "[JellyfishFollowShooterController] 飞行中切换目标，客户端直接返回", (ReadOnlySpan<(string, object)>)buffer);
			StartBackToPlayer(followShooterEntity);
			if (moveToTargetPoint)
			{
				StartMoveToTargetPoint(followShooterEntity);
			}
			return true;
		}
		if (BlackboardController.Instance.GetBooleanValueByEntity(((ObjectBase)followShooterEntity).Id, "IsInInteract") != true)
		{
			if (moveToTargetPoint)
			{
				StartMoveToTargetPoint(followShooterEntity);
			}
			return true;
		}
		int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)followShooterEntity).Id, "TargetEntityId");
		long num = ((entityIdByEntity.HasValue && entityIdByEntity.GetValueOrDefault() > 0) ? CreatureModel.Instance.GetCreatureDataId(entityIdByEntity.Value) : 0);
		if (num <= 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)followShooterEntity).Id);
			buffer2[1] = ("TargetEntityId", entityIdByEntity);
			buffer2[2] = ("moveToTargetPoint", moveToTargetPoint);
			instance2.Warn((ELogModule)48, (ELogAuthor)10, "[JellyfishFollowShooterController] 交互中切换目标时旧目标无效，跳过Leaved请求", (ReadOnlySpan<(string, object)>)buffer2);
			if (moveToTargetPoint)
			{
				StartMoveToTargetPoint(followShooterEntity);
			}
			return true;
		}
		PendingMoveToTargetPoint = (moveToTargetPoint ? (GetBestInteractPoint() as ThrowFollowShooterInteractPoint) : null);
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
		buffer3[0] = ("EntityId", ((ObjectBase)followShooterEntity).Id);
		buffer3[1] = ("TargetEntityId", entityIdByEntity);
		buffer3[2] = ("TargetCreatureDataId", num);
		buffer3[3] = ("MoveToTargetPoint", moveToTargetPoint);
		instance3.Info((ELogModule)48, (ELogAuthor)10, "[JellyfishFollowShooterController] 交互中切换目标，发送旧目标Leaved请求", (ReadOnlySpan<(string, object)>)buffer3);
		IsInRequest = true;
		UniTaskExtension.Then<bool>(RequestInteractPointEvent(num, (FollowShooterInteractPointEventType)1), (Action<bool>)((bool isSuccess) =>
		{
			IsInRequest = false;
			if (isSuccess)
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("EntityId", ((ObjectBase)followShooterEntity).Id);
				buffer4[1] = ("MoveToTargetPoint", moveToTargetPoint);
				instance4.Info((ELogModule)48, (ELogAuthor)10, "[JellyfishFollowShooterController] 目标切换Leaved请求成功，等待服务端通知", (ReadOnlySpan<(string, object)>)buffer4);
			}
			else
			{
				Log instance5 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
				buffer5[0] = ("EntityId", ((ObjectBase)followShooterEntity).Id);
				buffer5[1] = ("MoveToTargetPoint", moveToTargetPoint);
				instance5.Warn((ELogModule)48, (ELogAuthor)10, "[JellyfishFollowShooterController] 目标切换Leaved请求失败", (ReadOnlySpan<(string, object)>)buffer5);
				PendingMoveToTargetPoint = null;
			}
		}));
		return true;
	}

	private ISceneInteractPoint? GetBestInteractPoint()
	{
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(PlayerInfoModel.Instance.GetId().Value);
		return ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerSceneInteractComponent>() : null)?.GetBestInteractPoint();
	}

	private void StartMoveToTargetPoint(Entity followShooterEntity)
	{
		if (GetBestInteractPoint() is ThrowFollowShooterInteractPoint throwFollowShooterInteractPoint)
		{
			StartMoveToTargetPoint(followShooterEntity, throwFollowShooterInteractPoint);
		}
	}

	private void StartMoveToTargetPoint(Entity followShooterEntity, ThrowFollowShooterInteractPoint throwFollowShooterInteractPoint)
	{
		int id = ((ObjectBase)followShooterEntity).Id;
		Vector location = throwFollowShooterInteractPoint.GetLocation();
		EntityHandle entityHandle = throwFollowShooterInteractPoint.GetEntityHandle();
		WorldEntity entity = entityHandle.Entity;
		if (location != null && entity != null)
		{
			IsClearInteractData = false;
			StartListenInteractTargetRemoved(id, entityHandle);
			BlackboardController.Instance.SetEntityIdByEntity(id, "TargetEntityId", entityHandle.Id);
			BlackboardController.Instance.SetVectorValueByEntity(id, "TargetPoint", location.X, location.Y, location.Z);
			ClearCurrentInteractingPoint();
			int? pointId = AddInteractingPoint(throwFollowShooterInteractPoint);
			JellyfishFollowShooterModel.Instance.SetCurrentInteractingPoint(id, pointId);
			IgnoreCollision(followShooterEntity);
		}
	}

	public bool AttachToInteractTarget(Entity followShooterEntity, Entity targetEntity)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		ResetJellyfishLocation(followShooterEntity);
		TsBaseCharacter tsBaseCharacter = followShooterEntity.GetComponent<CharacterActorComponent>()?.Actor;
		AActor val = targetEntity.GetComponent<BaseActorComponent>()?.Owner;
		if (tsBaseCharacter == null || !((UnrealObject)tsBaseCharacter).IsValid() || val == null || !((UnrealObject)val).IsValid())
		{
			return false;
		}
		return AttachToActorController.Instance.AttachToActor((AActor?)(object)tsBaseCharacter, val, EDetachType.EntityDestroy, "JellyfishFollowShooter.AttachToInteractTarget", FName.NAME_None, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
	}

	private static void DetachFromInteractTarget(Entity followShooterEntity)
	{
		TsBaseCharacter tsBaseCharacter = followShooterEntity.GetComponent<CharacterActorComponent>()?.Actor;
		if (tsBaseCharacter != null && ((UnrealObject)tsBaseCharacter).IsValid())
		{
			AActor attachParentActor = ((AActor)tsBaseCharacter).GetAttachParentActor();
			if (attachParentActor != null && ((UnrealObject)attachParentActor).IsValid())
			{
				AttachToActorController.Instance.DetachActor((AActor?)(object)tsBaseCharacter, destroy: false, "JellyfishFollowShooter.DetachFromInteractTarget", (EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			}
		}
	}

	private bool TryRequestCustomExploreInteractAction(int entityId)
	{
		if (!(GetBestInteractPoint() is CustomExploreInteractPoint))
		{
			return false;
		}
		if (!CustomExploreInteractController.Instance.Start(entityId))
		{
			return false;
		}
		return CustomExploreInteractController.Instance.End(entityId);
	}

	private void ResetInteractData(Entity followShooterEntity)
	{
		if (!IsClearInteractData)
		{
			IsClearInteractData = true;
			DetachFromInteractTarget(followShooterEntity);
			int id = ((ObjectBase)followShooterEntity).Id;
			StopListenInteractTargetRemoved(id);
			BlackboardController.Instance.RemoveValueByEntity(id, "TargetEntityId");
			BlackboardController.Instance.RemoveValueByEntity(id, "TargetPoint");
			BlackboardController.Instance.SetBooleanValueByEntity(((ObjectBase)followShooterEntity).Id, "IsInInteract", value: false);
			RemoveThrowInteractingPoint(id);
			RestoreCollision(followShooterEntity);
		}
	}

	public void StartBackToPlayer(Entity followShooterEntity)
	{
		if (!CheckIsInFollow(followShooterEntity))
		{
			ResetInteractData(followShooterEntity);
			ResetJellyfishRotation(followShooterEntity);
			BlackboardController.Instance.SetBooleanValueByEntity(((ObjectBase)followShooterEntity).Id, "NeedBack", value: true);
		}
	}

	public void StartListenInteractTargetRemoved(int followShooterEntityId, EntityHandle targetHandle)
	{
		StopListenInteractTargetRemoved();
		JellyfishFollowShooterModel instance = JellyfishFollowShooterModel.Instance;
		int? interactingFollowShooterEntityId = instance.GetInteractingFollowShooterEntityId();
		if (!interactingFollowShooterEntityId.HasValue || interactingFollowShooterEntityId == followShooterEntityId)
		{
			instance.SetInteractTargetRemoveListener(targetHandle);
			EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(targetHandle, EEventName.RemoveEntity, OnInteractTargetRemoved);
		}
	}

	public void StopListenInteractTargetRemoved(int? followShooterEntityId = null)
	{
		JellyfishFollowShooterModel instance = JellyfishFollowShooterModel.Instance;
		int? interactingFollowShooterEntityId = instance.GetInteractingFollowShooterEntityId();
		if (interactingFollowShooterEntityId.HasValue && (!followShooterEntityId.HasValue || interactingFollowShooterEntityId == followShooterEntityId))
		{
			EntityHandle interactTargetRemoveListenerHandle = instance.GetInteractTargetRemoveListenerHandle();
			if (interactTargetRemoveListenerHandle != null)
			{
				EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(interactTargetRemoveListenerHandle, EEventName.RemoveEntity, OnInteractTargetRemoved);
			}
			instance.ClearInteractTargetRemoveListener();
		}
	}

	private void OnInteractTargetRemoved(ERemoveEntityType removeType, EntityHandle removedHandle)
	{
		int? interactingFollowShooterEntityId = JellyfishFollowShooterModel.Instance.GetInteractingFollowShooterEntityId();
		StopListenInteractTargetRemoved();
		if (interactingFollowShooterEntityId.HasValue)
		{
			Entity val = EntitySystem.Instance.Get(interactingFollowShooterEntityId.Value);
			if (val != null && ((ObjectBase)val).Valid)
			{
				StartBackToPlayer(val);
			}
		}
	}

	private void IgnoreCollision(Entity followShooterEntity)
	{
		TsBaseCharacter tsBaseCharacter = followShooterEntity.GetComponent<CharacterActorComponent>()?.Actor;
		if (tsBaseCharacter != null)
		{
			((UPrimitiveComponent)((ACharacter)tsBaseCharacter).CapsuleComponent).SetCollisionResponseToChannel((ECollisionChannel)0, (ECollisionResponse)1);
			((UPrimitiveComponent)((ACharacter)tsBaseCharacter).Mesh).SetCollisionResponseToChannel((ECollisionChannel)0, (ECollisionResponse)1);
		}
	}

	private void RestoreCollision(Entity followShooterEntity)
	{
		TsBaseCharacter tsBaseCharacter = followShooterEntity.GetComponent<CharacterActorComponent>()?.Actor;
		if (tsBaseCharacter != null)
		{
			((UPrimitiveComponent)((ACharacter)tsBaseCharacter).CapsuleComponent).SetCollisionResponseToChannel((ECollisionChannel)0, (ECollisionResponse)2);
			((UPrimitiveComponent)((ACharacter)tsBaseCharacter).Mesh).SetCollisionResponseToChannel((ECollisionChannel)0, (ECollisionResponse)2);
		}
	}

	private int? AddInteractingPoint(ISceneInteractPoint interactPoint)
	{
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(PlayerInfoModel.Instance.GetId().Value);
		return ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerSceneInteractComponent>() : null).AddInteractingPoint(interactPoint);
	}

	private void RemoveThrowInteractingPoint(int followShooterEntityId)
	{
		JellyfishFollowShooterModel instance = JellyfishFollowShooterModel.Instance;
		if (instance.GetInteractingFollowShooterEntityId() == followShooterEntityId)
		{
			int? currentInteractingPointId = instance.GetCurrentInteractingPointId();
			instance.ClearCurrentInteractingPoint();
			RemoveInteractingPoint(currentInteractingPointId);
		}
	}

	private void RemoveInteractingPoint(int? pointId)
	{
		if (pointId.HasValue)
		{
			WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(PlayerInfoModel.Instance.GetId().Value);
			((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerSceneInteractComponent>() : null)?.RemoveInteractingPoint(pointId.Value);
		}
	}

	private void ClearCurrentInteractingPoint()
	{
		JellyfishFollowShooterModel instance = JellyfishFollowShooterModel.Instance;
		int? interactingFollowShooterEntityId = instance.GetInteractingFollowShooterEntityId();
		if (!interactingFollowShooterEntityId.HasValue)
		{
			instance.ClearCurrentInteractingPoint();
		}
		else
		{
			RemoveThrowInteractingPoint(interactingFollowShooterEntityId.Value);
		}
	}

	public bool CheckIsInFollow(Entity followShooterEntity)
	{
		int id = ((ObjectBase)followShooterEntity).Id;
		return !BlackboardController.Instance.GetEntityIdByEntity(id, "TargetEntityId").HasValue;
	}

	[AsyncStateMachine(typeof(_003CRequestInteractPointEvent_003Ed__32))]
	public UniTask<bool> RequestInteractPointEvent(long creatureDataId, FollowShooterInteractPointEventType eventType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestInteractPointEvent_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.creatureDataId = creatureDataId;
		obj.eventType = eventType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestInteractPointEvent_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static EntityHandle? GetFollowShooter(int followShooterId)
	{
		EntityHandle playerFollowShooter = FollowUtils.GetPlayerFollowShooter(CreatureModel.Instance.GetPlayerId());
		WorldEntity worldEntity = playerFollowShooter?.Entity;
		if (playerFollowShooter == null || !playerFollowShooter.Valid || worldEntity == null)
		{
			Log.Instance.Warn((ELogModule)122, (ELogAuthor)10, "辅助机场景交互执行失败，当前辅助机不存在", new ReadOnlySpan<(string, object)>(("FollowShooterId", (object)followShooterId)));
			return null;
		}
		CreatureDataComponent component = ((Entity)worldEntity).GetComponent<CreatureDataComponent>();
		if (component != null && component.SummonCfgId == followShooterId)
		{
			return playerFollowShooter;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("FollowShooterId", followShooterId);
		buffer[1] = ("CurrentFollowShooterId", component?.SummonCfgId);
		buffer[2] = ("EntityId", ((ObjectBase)worldEntity).Id);
		instance.Warn((ELogModule)122, (ELogAuthor)10, "辅助机场景交互执行失败，当前辅助机与配置不匹配", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	public void ResetJellyfishRotation(Entity entity)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
		if (component != null)
		{
			FRotator actorRotation = component.ActorRotation;
			actorRotation.Pitch = 0f;
			component.SetActorRotation(actorRotation, "JellyfishInteractMachineAbility", sweep: false);
		}
	}

	private void ResetJellyfishLocation(Entity entity)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
		Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(((ObjectBase)entity).Id, "TargetPoint");
		if (component != null && vectorValueByEntity != null)
		{
			CharacterAnimationComponent component2 = entity.GetComponent<CharacterAnimationComponent>();
			FTransformDouble meshTransform = component2.GetMeshTransform();
			entity.GetComponent<BaseMoveComponent>()?.StopMoveNew("JellyfishFollowShooter.ResetJellyfishLocation");
			FVector val = vectorValueByEntity.ToFVector();
			component.SetActorLocation(FVectorDouble.op_Implicit(ref val), "JellyfishInteractMachineAbility", sweep: false);
			component2.SetModelBuffer(meshTransform, 200f);
		}
	}

	public void ActivateLight(Entity entity, float radius)
	{
		JellyfishFollowShooterModel instance = JellyfishFollowShooterModel.Instance;
		instance.AddActiveLightEntity(((ObjectBase)entity).Id, radius);
		instance.LightOwnerEntityId = ((ObjectBase)entity).Id;
		if (instance.LightMpc != null)
		{
			ApplyLightOwner();
		}
		else
		{
			LoadLightMpc();
		}
	}

	public void UpdateLightLocation(Entity entity)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		JellyfishFollowShooterModel instance = JellyfishFollowShooterModel.Instance;
		if (instance.LightMpc != null && instance.LightOwnerEntityId == ((ObjectBase)entity).Id)
		{
			BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
			Nullable val;
			if (component == null)
			{
				val = null;
			}
			else
			{
				AActor? owner = component.Owner;
				val = ((owner != null) ? new Nullable(owner.K2_GetActorLocation()) : ((Nullable)null));
			}
			Nullable val2 = val;
			if (val2.HasValue)
			{
				SetLightLocation(val2.Value);
			}
		}
	}

	public void DeactivateLight(Entity entity)
	{
		JellyfishFollowShooterModel instance = JellyfishFollowShooterModel.Instance;
		instance.RemoveActiveLightEntity(((ObjectBase)entity).Id);
		if (instance.LightOwnerEntityId == ((ObjectBase)entity).Id)
		{
			PromoteLastActiveLight();
		}
	}

	public void SetLightRadiusForGm(float radius)
	{
		JellyfishFollowShooterModel instance = JellyfishFollowShooterModel.Instance;
		instance.IsLightRadiusGmOverride = true;
		instance.GmLightRadius = radius;
		LoadLightMpc();
		ApplyGmLightRadius();
	}

	public void ClearLightMpcGmOverride()
	{
		JellyfishFollowShooterModel instance = JellyfishFollowShooterModel.Instance;
		instance.IsLightRadiusGmOverride = false;
		instance.GmLightRadius = 500f;
		ApplyLightOwner();
	}

	private void LoadLightMpc()
	{
		JellyfishFollowShooterModel model = JellyfishFollowShooterModel.Instance;
		if (model.LightMpcLoadResourceId != -1)
		{
			return;
		}
		string path = EffectUtil.GetEffectPath("MPC_JellyFishParameter");
		model.LightMpcLoadResourceId = ResourceSystem.Instance.LoadAsync<UMaterialParameterCollection>(path, (Action<UMaterialParameterCollection, string>)((UMaterialParameterCollection? asset, string _) =>
		{
			model.LightMpcLoadResourceId = -1;
			if (!ObjectUtils.IsValid((UObject)(object)asset))
			{
				Log.Instance.Error((ELogModule)48, (ELogAuthor)10, "水母发光MPC加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
			}
			else
			{
				model.LightMpc = asset;
				ApplyLightOwner();
			}
		}), 100, "js_undefined");
	}

	private void ApplyLightOwner()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		JellyfishFollowShooterModel instance = JellyfishFollowShooterModel.Instance;
		if (instance.LightMpc == null)
		{
			return;
		}
		if (!instance.LightOwnerEntityId.HasValue)
		{
			SetLightSwitch(enable: false);
			return;
		}
		Entity val = EntitySystem.Instance.Get(instance.LightOwnerEntityId.Value);
		if (val == null || !((ObjectBase)val).Valid)
		{
			instance.RemoveActiveLightEntity(instance.LightOwnerEntityId.Value);
			PromoteLastActiveLight();
		}
		else
		{
			SetLightSwitch(enable: true);
			SetLightScalarParameter(JellyfishFollowDefine.LIGHT_RADIUS_PARAMETER, instance.IsLightRadiusGmOverride ? instance.GmLightRadius : instance.GetActiveLightRadius(((ObjectBase)val).Id));
		}
	}

	private void PromoteLastActiveLight()
	{
		JellyfishFollowShooterModel instance = JellyfishFollowShooterModel.Instance;
		while (true)
		{
			int? lastActiveLightEntityId;
			int? num = (lastActiveLightEntityId = instance.GetLastActiveLightEntityId());
			if (!num.HasValue)
			{
				break;
			}
			Entity val = EntitySystem.Instance.Get(lastActiveLightEntityId.Value);
			if (val != null && ((ObjectBase)val).Valid)
			{
				instance.LightOwnerEntityId = lastActiveLightEntityId;
				ApplyLightOwner();
				return;
			}
			instance.RemoveActiveLightEntity(lastActiveLightEntityId.Value);
		}
		instance.LightOwnerEntityId = null;
		SetLightSwitch(enable: false);
	}

	private void SetLightLocation(FVector location)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		UMaterialParameterCollection lightMpc = JellyfishFollowShooterModel.Instance.LightMpc;
		if (lightMpc != null)
		{
			UWorld? world = GlobalData.World;
			FName lIGHT_LOCATION_PARAMETER = JellyfishFollowDefine.LIGHT_LOCATION_PARAMETER;
			FLinearColor val = new FLinearColor(ref location);
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world, lightMpc, lIGHT_LOCATION_PARAMETER, ref val);
		}
	}

	private void SetLightSwitch(bool enable)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SetLightScalarParameter(JellyfishFollowDefine.LIGHT_SWITCH_PARAMETER, enable ? 1f : 0f);
	}

	private void ApplyGmLightRadius()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		JellyfishFollowShooterModel instance = JellyfishFollowShooterModel.Instance;
		if (instance.IsLightRadiusGmOverride && instance.LightMpc != null)
		{
			SetLightScalarParameter(JellyfishFollowDefine.LIGHT_RADIUS_PARAMETER, instance.GmLightRadius);
		}
	}

	private void SetLightScalarParameter(FName parameterName, float value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		UMaterialParameterCollection lightMpc = JellyfishFollowShooterModel.Instance.LightMpc;
		if (lightMpc != null)
		{
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, lightMpc, parameterName, value);
		}
	}

	private void ClearLightMpc()
	{
		JellyfishFollowShooterModel instance = JellyfishFollowShooterModel.Instance;
		SetLightSwitch(enable: false);
		if (instance.LightMpcLoadResourceId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(instance.LightMpcLoadResourceId);
		}
		instance.ClearLightState();
	}

	public static JellyfishFollowShooterController GetOrCreateInstance()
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
		_Instance = new JellyfishFollowShooterController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static JellyfishFollowShooterController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
