using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;
using UnrealEngine;

public class CharacterAttachComponent : EntityComponent, IStaticVariableResetter
{
	private static bool IsShowDebugLog;

	private EntityHandle? AttachTargetHandle;

	private Nullable AttachTag;

	private int AttachPartInfoIndex;

	private FName AttachSocketName = FName.NAME_None;

	private readonly Vector AttachSocketOffset = Vector.Create();

	private EAttachState AttachState = EAttachState.Detach;

	private CreatureDataComponent? CreatureDataComp;

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComp;

	private BaseTagComponent? TagComp;

	private int? MoveCompDisableHandle;

	private List<EntityHandle>? FollowerList;

	private bool Initial;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		FollowerList = new List<EntityHandle>();
		AttachTag = null;
		AttachTargetHandle = null;
		AttachState = EAttachState.Detach;
		MoveCompDisableHandle = null;
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		Initial = true;
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDeadTargetSelf, OnEntityDead);
		return true;
	}

	protected override void OnActivate()
	{
		InitAttachToTarget();
		InitAttachToThis();
	}

	private void InitAttachToTarget()
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		if (creatureDataComp == null || !((EntityComponent)creatureDataComp).Valid || !CreatureDataComp.PbCombineTargetServerId.HasValue)
		{
			return;
		}
		long value = CreatureDataComp.PbCombineTargetServerId.Value;
		int entityId = CreatureModel.Instance.GetEntityId(value);
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return;
		}
		EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(val);
		CharacterAttachComponent component = val.GetComponent<CharacterAttachComponent>();
		if (component == null || !((EntityComponent)component).Valid || component.HasFollower(CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity)))
		{
			return;
		}
		CombinePartInfo followerAttachInfo = component.GetFollowerAttachInfo(value);
		if (followerAttachInfo == null)
		{
			return;
		}
		CharacterPartComponent component2 = ((Entity)handleByEntity.Entity).GetComponent<CharacterPartComponent>();
		if (component2 != null && ((EntityComponent)component2).Valid)
		{
			CharacterPart partByIndex = component2.GetPartByIndex(followerAttachInfo.PartId);
			if (partByIndex != null && !FNameUtil.IsNothing(partByIndex.CombinePartSocketName))
			{
				Vector offsetPos = followerAttachInfo.OffsetPos;
				float num = ((offsetPos != null) ? offsetPos.X : 0f);
				Vector offsetPos2 = followerAttachInfo.OffsetPos;
				float num2 = ((offsetPos2 != null) ? offsetPos2.Y : 0f);
				Vector offsetPos3 = followerAttachInfo.OffsetPos;
				FVector socketOffset = new FVector(num, num2, (offsetPos3 != null) ? offsetPos3.Z : 0f);
				StartAttachToTarget(handleByEntity, partByIndex.CombinePartSocketName.Value, socketOffset, followerAttachInfo.PartId, null);
				AttachToTarget(handleByEntity, null, isSendToServer: false);
			}
		}
	}

	private void InitAttachToThis()
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		if (creatureDataComp == null || !((EntityComponent)creatureDataComp).Valid || CreatureDataComp.PbCombinePartInfoList == null)
		{
			return;
		}
		List<CombinePartInfo> pbCombinePartInfoList = CreatureDataComp.PbCombinePartInfoList;
		if (pbCombinePartInfoList == null)
		{
			return;
		}
		int i = 0;
		for (int count = pbCombinePartInfoList.Count; i < count; i++)
		{
			CombinePartInfo val = pbCombinePartInfoList[i];
			int entityId = CreatureModel.Instance.GetEntityId(val.CombinerEntityId);
			Entity val2 = EntitySystem.Instance.Get(entityId);
			if (val2 == null || !((ObjectBase)val2).Valid)
			{
				continue;
			}
			EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity);
			CharacterAttachComponent component = val2.GetComponent<CharacterAttachComponent>();
			if (component != null && ((EntityComponent)component).Valid && !HasFollower(CharacterModel.Instance.GetHandleByEntity(val2)))
			{
				CharacterPartComponent component2 = val2.GetComponent<CharacterPartComponent>();
				if (component2 == null || !((EntityComponent)component2).Valid)
				{
					break;
				}
				CharacterPart partByIndex = component2.GetPartByIndex(val.PartId);
				if (partByIndex == null || FNameUtil.IsNothing(partByIndex.CombinePartSocketName))
				{
					break;
				}
				Vector offsetPos = val.OffsetPos;
				float num = ((offsetPos != null) ? offsetPos.X : 0f);
				Vector offsetPos2 = val.OffsetPos;
				float num2 = ((offsetPos2 != null) ? offsetPos2.Y : 0f);
				Vector offsetPos3 = val.OffsetPos;
				FVector socketOffset = new FVector(num, num2, (offsetPos3 != null) ? offsetPos3.Z : 0f);
				component.StartAttachToTarget(handleByEntity, partByIndex.CombinePartSocketName.Value, socketOffset, val.PartId, null);
				component.AttachToTarget(handleByEntity, null, isSendToServer: false);
			}
		}
	}

	public void StartAttachToTarget(EntityHandle targetHandle, FName socketName, FVector socketOffset, int partInfoIndex, Nullable tag)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		_ = IsShowDebugLog;
		if (!CheckValid())
		{
			return;
		}
		DetachFromHost(isDetachFollower: false, isRecursion: false, isNotifyServer: true);
		WorldEntity? entity = targetHandle.Entity;
		CharacterActorComponent characterActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
		{
			AttachTargetHandle = targetHandle;
			AttachTag = tag;
			AttachPartInfoIndex = partInfoIndex;
			AttachSocketName = socketName;
			Vector attachSocketOffset = AttachSocketOffset;
			FVectorDouble val = FVectorDouble.op_Implicit(ref socketOffset);
			attachSocketOffset.DeepCopy(ref val);
			AttachState = EAttachState.Attaching;
			CharacterMoveComponent? moveComp = MoveComp;
			MoveCompDisableHandle = ((moveComp != null) ? new int?(((EntityComponent)moveComp).Disable("CharacterAttachComponent Disable")) : ((int?)null));
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp != null && ((EntityComponent)actorComp).Valid)
			{
				ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)0,
					Context = "[CharacterAttachComponent.StartAttachToTarget]"
				});
				((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).IgnoreActorWhenMoving((AActor)(object)characterActorComponent.Actor, true);
				((UPrimitiveComponent)((ACharacter)characterActorComponent.Actor).CapsuleComponent).IgnoreActorWhenMoving((AActor)(object)ActorComp.Actor, true);
			}
			_ = IsShowDebugLog;
		}
	}

	public void AttachToTarget(EntityHandle targetHandle, long? preMessageId, bool isSendToServer)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		_ = IsShowDebugLog;
		if (!CheckValid())
		{
			return;
		}
		WorldEntity? entity = targetHandle.Entity;
		CharacterActorComponent characterActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || characterActorComponent.SkeletalMesh == null)
		{
			return;
		}
		if (AttachState != EAttachState.Attaching || AttachTargetHandle != targetHandle)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)58, "Attach到目标失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid)
		{
			return;
		}
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && ((EntityComponent)tagComp).Valid)
		{
			ActorComp.Owner.K2_AttachToComponent((USceneComponent)(object)characterActorComponent.SkeletalMesh, AttachSocketName, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, false, true);
			if (AttachTag.HasValue)
			{
				TagComp.AddTag(GameplayTagExtensions.TagId(AttachTag.Value));
			}
			AttachState = EAttachState.Attach;
			AttachToHost();
			if (isSendToServer)
			{
				ExecuteCombineEntitiesRequest(preMessageId.Value);
			}
			_ = IsShowDebugLog;
		}
	}

	public void DetachFromHost(bool isDetachFollower, bool isRecursion, bool isNotifyServer, long? preMessageId = null)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckValid())
		{
			return;
		}
		if (AttachState == EAttachState.Attach)
		{
			_ = IsShowDebugLog;
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp != null)
			{
				actorComp.Owner.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			}
			EntityHandle? attachTargetHandle = AttachTargetHandle;
			object obj;
			if (attachTargetHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = attachTargetHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
			}
			CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
			if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
			{
				CharacterActorComponent? actorComp2 = ActorComp;
				if (actorComp2 != null)
				{
					AActor? owner = actorComp2.Owner;
					if (owner != null)
					{
						owner.K2_SetActorRotation(characterActorComponent.ActorRotation, true);
					}
				}
			}
			else
			{
				CharacterActorComponent? actorComp3 = ActorComp;
				if (actorComp3 != null)
				{
					AActor? owner2 = actorComp3.Owner;
					if (owner2 != null)
					{
						owner2.K2_SetActorRotation(new FRotator
						{
							Yaw = (ActorComp?.ActorRotationProxy.Yaw ?? 0f)
						}, true);
					}
				}
			}
			if (isNotifyServer)
			{
				ExecuteDissolveCombineRelationRequest(preMessageId);
			}
			_ = IsShowDebugLog;
		}
		if (isDetachFollower)
		{
			DetachFollower(isRecursion, isNotifyServer);
		}
		ClearAttachState();
		RemoveFromHost();
	}

	private void DetachFollower(bool isRecursion, bool isNotifyServer, long? preMessageId = null)
	{
		for (int num = FollowerList.Count - 1; num >= 0; num--)
		{
			EntityHandle entityHandle = FollowerList[num];
			WorldEntity? entity = entityHandle.Entity;
			if (entity != null && ((ObjectBase)entity).Valid)
			{
				CharacterAttachComponent component = ((Entity)entityHandle.Entity).GetComponent<CharacterAttachComponent>();
				if (component != null && ((EntityComponent)component).Valid)
				{
					component.DetachFromHost(isRecursion, isRecursion, isNotifyServer, preMessageId);
				}
			}
		}
		FollowerList.Clear();
	}

	private void AttachToHost()
	{
		EntityHandle? attachTargetHandle = AttachTargetHandle;
		if (attachTargetHandle != null && attachTargetHandle.Valid)
		{
			CharacterAttachComponent component = ((Entity)AttachTargetHandle.Entity).GetComponent<CharacterAttachComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				component.AddFollower(CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity));
			}
		}
	}

	private void RemoveFromHost()
	{
		EntityHandle? attachTargetHandle = AttachTargetHandle;
		if (attachTargetHandle != null && attachTargetHandle.Valid)
		{
			CharacterAttachComponent component = ((Entity)AttachTargetHandle.Entity).GetComponent<CharacterAttachComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				component.RemoveFollower(CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity));
			}
		}
	}

	private void AddFollower(EntityHandle? follower)
	{
		if (follower != null && follower.Valid && !FollowerList.Contains(follower))
		{
			FollowerList.Add(follower);
		}
	}

	private void RemoveFollower(EntityHandle? follower)
	{
		if (follower != null && follower.Valid)
		{
			int num = FollowerList.IndexOf(follower);
			if (num >= 0)
			{
				FollowerList.RemoveAt(num);
			}
		}
	}

	public bool HasFollower(EntityHandle? follower)
	{
		if (!CheckValid())
		{
			return false;
		}
		if (follower == null || !follower.Valid)
		{
			return false;
		}
		return FollowerList.Contains(follower);
	}

	public CombinePartInfo? GetFollowerAttachInfo(long followerServerId)
	{
		if (!CheckValid())
		{
			return null;
		}
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		if (creatureDataComp == null || !((EntityComponent)creatureDataComp).Valid || CreatureDataComp.PbCombinePartInfoList == null)
		{
			return null;
		}
		List<CombinePartInfo> pbCombinePartInfoList = CreatureDataComp.PbCombinePartInfoList;
		if (pbCombinePartInfoList == null || pbCombinePartInfoList.Count <= 0)
		{
			return null;
		}
		int i = 0;
		for (int count = pbCombinePartInfoList.Count; i < count; i++)
		{
			CombinePartInfo val = pbCombinePartInfoList[i];
			if (val.CombinerEntityId != followerServerId)
			{
				return val;
			}
		}
		return null;
	}

	private bool CheckValid()
	{
		return Initial;
	}

	private void ExecuteCombineEntitiesRequest(long preMessageId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		_ = IsShowDebugLog;
		CombineEntitiesRequest val = new CombineEntitiesRequest();
		CombinePartInfo val2 = new CombinePartInfo();
		val2.CombinerEntityId = CreatureModel.Instance.GetCreatureDataId(((ObjectBase)((EntityComponent)this).Entity).Id);
		val2.OffsetPos = new Vector
		{
			X = (float)AttachSocketOffset.X,
			Y = (float)AttachSocketOffset.Y,
			Z = (float)AttachSocketOffset.Z
		};
		val2.OffsetRotate = new Rotator
		{
			Pitch = 0f,
			Yaw = 0f,
			Roll = 0f
		};
		val2.PartId = AttachPartInfoIndex;
		val.CombinePartInfo = val2;
		val.TargetEntity = CreatureModel.Instance.GetCreatureDataId(AttachTargetHandle.Id);
		CombatNet.Instance.Call((ERequestMessageId)29749, ((EntityComponent)this).Entity, (IMessage)(object)val, (IMessage msg) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			CombineEntitiesResponse val3 = (CombineEntitiesResponse)msg;
			if ((int)val3.ErrorCode != 0)
			{
				if (IsShowDebugLog)
				{
					CombatLog instance = CombatLog.Instance;
					Entity entity = ((EntityComponent)this).Entity;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("ErrorCode", val3.ErrorCode);
					buffer[1] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
					buffer[2] = ("TargetEntityId", AttachTargetHandle?.Id);
					instance.Warn(CombatLog.EDebugModule.Request, entity, "执行合体失败", buffer);
				}
				DetachFromHost(isDetachFollower: false, isRecursion: false, isNotifyServer: false);
			}
			else
			{
				_ = IsShowDebugLog;
			}
		}, preMessageId);
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void AddCombineEntitiesRelationNotify(Entity? entity, AddCombineEntitiesRelationNotify data, CombatCommon? combatCommon = null)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		_ = IsShowDebugLog;
		if (entity == null)
		{
			return;
		}
		CharacterAttachComponent component = entity.GetComponent<CharacterAttachComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		CombinePartInfo combinePartInfo = data.CombinePartInfo;
		if (combinePartInfo == null)
		{
			return;
		}
		int entityId = CreatureModel.Instance.GetEntityId(data.TargetEntity);
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null || !((ObjectBase)val).Valid)
		{
			Log.Instance.Info((ELogModule)29, (ELogAuthor)58, "同步合体失败，因为合体目标非法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(val);
		CharacterPartComponent component2 = ((Entity)handleByEntity.Entity).GetComponent<CharacterPartComponent>();
		if (component2 != null && ((EntityComponent)component2).Valid)
		{
			CharacterPart partByIndex = component2.GetPartByIndex(combinePartInfo.PartId);
			if (partByIndex != null && !FNameUtil.IsNothing(partByIndex.CombinePartSocketName))
			{
				Vector offsetPos = combinePartInfo.OffsetPos;
				float num = ((offsetPos != null) ? offsetPos.X : 0f);
				Vector offsetPos2 = combinePartInfo.OffsetPos;
				float num2 = ((offsetPos2 != null) ? offsetPos2.Y : 0f);
				Vector offsetPos3 = combinePartInfo.OffsetPos;
				FVector socketOffset = new FVector(num, num2, (offsetPos3 != null) ? offsetPos3.Z : 0f);
				component.StartAttachToTarget(handleByEntity, partByIndex.CombinePartSocketName.GetValueOrDefault(), socketOffset, combinePartInfo.PartId, null);
				component.AttachToTarget(handleByEntity, null, isSendToServer: false);
				_ = IsShowDebugLog;
			}
		}
	}

	private void ExecuteDissolveCombineRelationRequest(long? preMessageId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		_ = IsShowDebugLog;
		DissolveCombineRelationRequest val = new DissolveCombineRelationRequest();
		val.EntityA = CreatureModel.Instance.GetCreatureDataId(((ObjectBase)((EntityComponent)this).Entity).Id);
		val.EntityB = CreatureModel.Instance.GetCreatureDataId(AttachTargetHandle.Id);
		CombatNet.Instance.Call((ERequestMessageId)22155, ((EntityComponent)this).Entity, (IMessage)(object)val, (IMessage msg) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			DissolveCombineRelationResponse val2 = (DissolveCombineRelationResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				_ = IsShowDebugLog;
				CombatLog instance = CombatLog.Instance;
				Entity entity = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("ErrorCode", val2.ErrorCode);
				buffer[1] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer[2] = ("TargetEntityId", AttachTargetHandle?.Id);
				instance.Warn(CombatLog.EDebugModule.Request, entity, "执行解体失败", buffer);
			}
			else if (IsShowDebugLog)
			{
				_ = IsShowDebugLog;
			}
		}, preMessageId);
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void RemoveCombineRelationNotify(Entity? entity, RemoveCombineRelationNotify data, CombatCommon? combatCommon = null)
	{
		_ = IsShowDebugLog;
		if (entity != null)
		{
			CharacterAttachComponent component = entity.GetComponent<CharacterAttachComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				component.DetachFromHost(isDetachFollower: false, isRecursion: false, isNotifyServer: false);
				_ = IsShowDebugLog;
			}
		}
	}

	public void SetEnableDebugLog(bool isShowDebugLog)
	{
		IsShowDebugLog = isShowDebugLog;
	}

	private void ClearAttachState()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (AttachState == EAttachState.Detach)
		{
			return;
		}
		if (AttachTag.HasValue)
		{
			TagComp?.RemoveTag(GameplayTagExtensions.TagId(AttachTag.Value));
			AttachTag = null;
		}
		if (MoveCompDisableHandle.HasValue)
		{
			CharacterMoveComponent? moveComp = MoveComp;
			if (moveComp != null)
			{
				((EntityComponent)moveComp).Enable((int?)MoveCompDisableHandle.Value, "CharacterAttachComponent Enable");
			}
			MoveCompDisableHandle = null;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			((ACharacter)ActorComp.Actor).CharacterMovement.SetDefaultMovementMode();
			EntityHandle? attachTargetHandle = AttachTargetHandle;
			object obj;
			if (attachTargetHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = attachTargetHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
			}
			CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
			if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
			{
				((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).IgnoreActorWhenMoving((AActor)(object)characterActorComponent.Actor, false);
				((UPrimitiveComponent)((ACharacter)characterActorComponent.Actor).CapsuleComponent).IgnoreActorWhenMoving((AActor)(object)ActorComp.Actor, false);
			}
		}
		AttachTargetHandle = null;
		AttachSocketName = FName.op_Implicit((string)null);
		AttachState = EAttachState.Detach;
	}

	private void OnEntityDead()
	{
		DetachFromHost(isDetachFollower: true, isRecursion: false, isNotifyServer: false);
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDeadTargetSelf, OnEntityDead);
		DetachFromHost(isDetachFollower: true, isRecursion: false, isNotifyServer: false);
		ActorComp = null;
		MoveComp = null;
		TagComp = null;
		Initial = false;
		return true;
	}

	static CharacterAttachComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		IsShowDebugLog = false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterAttachComponent characterAttachComponent = (CharacterAttachComponent)(object)componentTemplate;
		if (characterAttachComponent.AttachTargetHandle == null)
		{
			AttachTargetHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttachTargetHandle), "AttachTargetHandle"))
		{
			return false;
		}
		AttachTag = characterAttachComponent.AttachTag;
		AttachPartInfoIndex = characterAttachComponent.AttachPartInfoIndex;
		AttachSocketName = characterAttachComponent.AttachSocketName;
		if (characterAttachComponent.AttachSocketOffset != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttachSocketOffset), "AttachSocketOffset"))
		{
			return false;
		}
		AttachState = characterAttachComponent.AttachState;
		if (characterAttachComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (characterAttachComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterAttachComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterAttachComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		MoveCompDisableHandle = characterAttachComponent.MoveCompDisableHandle;
		if (characterAttachComponent.FollowerList == null)
		{
			FollowerList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FollowerList), "FollowerList"))
		{
			return false;
		}
		Initial = characterAttachComponent.Initial;
		return true;
	}

	public CharacterAttachComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
