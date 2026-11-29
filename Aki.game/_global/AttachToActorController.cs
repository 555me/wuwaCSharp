using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.CreatureTools;
using UnrealEngine;

[Controller(0)]
public class AttachToActorController : ControllerBase
{
	private const int ATTACH_REASON_LENGTH_LIMIT = 4;

	private static AttachToActorController? _Instance;

	public static AttachToActorController Instance => _Instance;

	public bool AttachToActor(AActor? actor, AActor? parentActor, EDetachType detachType, string reason, Nullable socketName, EAttachmentRule locationRule, EAttachmentRule rotationRule, EAttachmentRule scaleRule, bool bWeldSimulatedBodies, bool doAttach = true, bool ignoreTargetLocationX = false, bool ignoreTargetLocationY = false, bool ignoreTargetLocationZ = false)
	{
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(reason))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "AttachToActor的Reason不能使用undefined", new ReadOnlySpan<(string, object)>(("Entity", (object)"AttachToActorController")));
			return false;
		}
		if (reason.Length < 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("限制的字符数量", 4);
			instance.Error((ELogModule)9, (ELogAuthor)3, "AttachToActor的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "actor无效", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
			return false;
		}
		if (parentActor == null || !((UnrealObject)parentActor).IsValid())
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "parentActor无效", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
			return false;
		}
		if (!(parentActor is IBPI_CreatureInterface_C iBPI_CreatureInterface_C))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("ActorName", ((UnrealUObject)parentActor).GetName());
			buffer2[1] = ("Reason", reason);
			instance2.Error((ELogModule)9, (ELogAuthor)3, "parentActor未实现接口CreatureInterface", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		int entityId = iBPI_CreatureInterface_C.GetEntityId();
		if (entityId == 0)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("ActorName", ((UnrealUObject)parentActor).GetName());
			buffer3[1] = ("Reason", reason);
			instance3.Error((ELogModule)9, (ELogAuthor)3, "entityId无效", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		AttachToActorModel instance4 = AttachToActorModel.Instance;
		if (!instance4.AddEntityActor(entityId, actor, parentActor, reason, detachType))
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
			buffer4[0] = ("ActorName", ((UnrealUObject)parentActor).GetName());
			buffer4[1] = ("Reason", reason);
			instance5.Error((ELogModule)9, (ELogAuthor)3, "actor添加失败", (ReadOnlySpan<(string, object)>)buffer4);
			return false;
		}
		if (doAttach && !TryAttachToActor(actor, parentActor, socketName, locationRule, rotationRule, scaleRule, bWeldSimulatedBodies, ignoreTargetLocationX, ignoreTargetLocationY, ignoreTargetLocationZ))
		{
			RemoveEntityActorAfterAttachFailed(instance4, entityId, actor, reason);
			return false;
		}
		actor.OnEndPlay.Add((Action<AActor, TEnumAsByte<EEndPlayReason>>)OnEndPlay);
		return true;
	}

	public bool AttachToComponent(AActor? actor, USceneComponent? parentComponent, EDetachType detachType, string reason, Nullable socketName, EAttachmentRule locationRule, EAttachmentRule rotationRule, EAttachmentRule scaleRule, bool bWeldSimulatedBodies, bool doAttach = true, bool ignoreTargetLocationX = false, bool ignoreTargetLocationY = false, bool ignoreTargetLocationZ = false)
	{
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(reason))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "AttachToComponent的Reason不能使用undefined", new ReadOnlySpan<(string, object)>(("Entity", (object)typeof(AttachToActorController).Name)));
			return false;
		}
		if (reason.Length < 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("限制的字符数量", 4);
			instance.Error((ELogModule)9, (ELogAuthor)3, "AttachToComponent的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "actor无效", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
			return false;
		}
		if (parentComponent == null || !((UnrealObject)parentComponent).IsValid())
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "parentComponent无效", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
			return false;
		}
		AActor owner = ((UActorComponent)parentComponent).GetOwner();
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "parentActor无效", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
			return false;
		}
		if (!(owner is IBPI_CreatureInterface_C iBPI_CreatureInterface_C))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("ActorName", ((UnrealUObject)owner).GetName());
			buffer2[1] = ("Reason", reason);
			instance2.Error((ELogModule)9, (ELogAuthor)3, "ParentActor未实现接口CreatureInterface", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		int entityId = iBPI_CreatureInterface_C.GetEntityId();
		if (entityId == 0)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("ActorName", ((UnrealUObject)owner).GetName());
			buffer3[1] = ("Reason", reason);
			instance3.Error((ELogModule)9, (ELogAuthor)3, "entityId无效", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		AttachToActorModel instance4 = AttachToActorModel.Instance;
		if (!instance4.AddEntityActor(entityId, actor, owner, reason, detachType))
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
			buffer4[0] = ("ActorName", ((UnrealUObject)owner).GetName());
			buffer4[1] = ("Reason", reason);
			instance5.Error((ELogModule)9, (ELogAuthor)3, "actor添加失败", (ReadOnlySpan<(string, object)>)buffer4);
			return false;
		}
		if (doAttach && !TryAttachToComponent(actor, parentComponent, socketName, locationRule, rotationRule, scaleRule, bWeldSimulatedBodies, ignoreTargetLocationX, ignoreTargetLocationY, ignoreTargetLocationZ))
		{
			RemoveEntityActorAfterAttachFailed(instance4, entityId, actor, reason);
			return false;
		}
		actor.OnEndPlay.Add((Action<AActor, TEnumAsByte<EEndPlayReason>>)OnEndPlay);
		return true;
	}

	private void OnEndPlay(AActor? actor, TEnumAsByte<EEndPlayReason> reason)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (actor == null)
		{
			return;
		}
		EEndPlayReason val = TEnumAsByte<EEndPlayReason>.op_Implicit(reason);
		if ((int)val == 2 || (int)val == 4)
		{
			return;
		}
		AttachToActorModel instance = AttachToActorModel.Instance;
		if (instance == null)
		{
			return;
		}
		int entityIdByActor = instance.GetEntityIdByActor(actor);
		AttachActorItem attachActorItem = instance.GetAttachActorItem(entityIdByActor, actor);
		if (attachActorItem == null)
		{
			return;
		}
		EDetachType? detachType = attachActorItem.DetachType;
		if (detachType.HasValue)
		{
			switch (detachType.GetValueOrDefault())
			{
			case EDetachType.DestroyExternal:
				DetachActorByEntity(actor, "AttachToActorController.OnEndPlay DestroyExternal", entityIdByActor, destroy: false, (EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
				break;
			case EDetachType.ManualDestroy:
			case EDetachType.EntityDestroy:
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("EntityId", entityIdByActor);
				buffer[1] = ("ActorName", attachActorItem.Name);
				buffer[2] = ("ParentActorName", attachActorItem.ParentActorName);
				buffer[3] = ("DetachType", attachActorItem.DetachType);
				instance2.Error((ELogModule)9, (ELogAuthor)3, "非法删除Attach的Actor", (ReadOnlySpan<(string, object)>)buffer);
				DetachActorByEntity(actor, "AttachToActorController.OnEndPlay ManualDestroy", entityIdByActor, destroy: false, (EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
				break;
			}
			}
		}
	}

	public bool DetachActor(AActor? srcActor, bool destroy, string reason, EDetachmentRule locationRule, EDetachmentRule rotationRule, EDetachmentRule scaleRule)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(reason))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "AttachActor: RemoveActor的Reason不能使用undefined", new ReadOnlySpan<(string, object)>(("Entity", (object)typeof(AttachToActorController).Name)));
			return false;
		}
		if (reason.Length < 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("限制的字符数量", 4);
			instance.Error((ELogModule)9, (ELogAuthor)3, "AttachActor: RemoveActor的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (srcActor == null || !((UnrealObject)srcActor).IsValid())
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "srcActor无效", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
			return false;
		}
		AActor attachParentActor = srcActor.GetAttachParentActor();
		if (attachParentActor == null || !((UnrealObject)attachParentActor).IsValid())
		{
			int entityIdByActor = AttachToActorModel.Instance.GetEntityIdByActor(srcActor);
			if (entityIdByActor != 0)
			{
				return DetachActorByEntity(srcActor, reason, entityIdByActor, destroy, locationRule, rotationRule, scaleRule);
			}
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Name", ((UnrealUObject)srcActor).GetName());
			buffer2[1] = ("Reason", reason);
			instance2.Error((ELogModule)9, (ELogAuthor)3, "AttachActor: entityActor无效", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (!(attachParentActor is IBPI_CreatureInterface_C iBPI_CreatureInterface_C))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("ActorName", ((UnrealUObject)attachParentActor).GetName());
			buffer3[1] = ("Reason", reason);
			instance3.Error((ELogModule)9, (ELogAuthor)3, "AttachActor: Actor未实现接口CreatureInterface", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		int entityId = iBPI_CreatureInterface_C.GetEntityId();
		if (entityId == 0)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
			buffer4[0] = ("ActorName", ((UnrealUObject)attachParentActor).GetName());
			buffer4[1] = ("Reason", reason);
			instance4.Error((ELogModule)9, (ELogAuthor)3, "AttachActor: entityId无效", (ReadOnlySpan<(string, object)>)buffer4);
			return false;
		}
		return DetachActorByEntity(srcActor, reason, entityId, destroy, locationRule, rotationRule, scaleRule);
	}

	public bool DetachActorByEntity(AActor? srcActor, string reason, int entityId, bool destroy, EDetachmentRule locationRule, EDetachmentRule rotationRule, EDetachmentRule scaleRule)
	{
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(reason))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "AttachActor: RemoveActor的Reason不能使用undefined", new ReadOnlySpan<(string, object)>(("Entity", (object)typeof(AttachToActorController).Name)));
			return false;
		}
		if (reason.Length < 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("限制的字符数量", 4);
			instance.Error((ELogModule)9, (ELogAuthor)3, "AttachActor: RemoveActor的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (srcActor == null || !((UnrealObject)srcActor).IsValid())
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "srcActor无效", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
			return false;
		}
		if (entityId == 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", entityId);
			buffer2[1] = ("ActorName", ((UnrealUObject)srcActor).GetName());
			buffer2[2] = ("Reason", reason);
			instance2.Error((ELogModule)9, (ELogAuthor)3, "AttachActor: entityId无效", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		AttachToActorModel instance3 = AttachToActorModel.Instance;
		if (instance3.GetAttachActorItem(entityId, srcActor) == null)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("EntityId", entityId);
			buffer3[1] = ("ActorName", ((UnrealUObject)srcActor).GetName());
			buffer3[2] = ("Reason", reason);
			instance4.Error((ELogModule)9, (ELogAuthor)3, "AttachActor: attachActorItem无效", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		srcActor.OnEndPlay.Remove((Action<AActor, TEnumAsByte<EEndPlayReason>>)OnEndPlay);
		if (!instance3.RemoveEntityActor(entityId, srcActor, reason))
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
			buffer4[0] = ("EntityId", entityId);
			buffer4[1] = ("ActorName", ((UnrealUObject)srcActor).GetName());
			buffer4[2] = ("Reason", reason);
			instance5.Error((ELogModule)9, (ELogAuthor)3, "AttachActor: Detach Actor 失败", (ReadOnlySpan<(string, object)>)buffer4);
			return false;
		}
		if (destroy)
		{
			ClearLocationAxisFilteredAttach(srcActor);
			srcActor.K2_DestroyActor();
			return true;
		}
		ClearLocationAxisFilteredAttach(srcActor);
		srcActor.K2_DetachFromActor(locationRule, rotationRule, scaleRule);
		return true;
	}

	public bool DetachActorsBeforeDestroyEntity(EntityHandle handle)
	{
		if (handle == null || !handle.Valid)
		{
			return true;
		}
		AttachActorEntry attachActorEntry = AttachToActorModel.Instance.GetAttachActorEntry(handle.Id);
		if (attachActorEntry == null)
		{
			return true;
		}
		IReadOnlyList<AttachActorItem> attachActorItems = attachActorEntry.GetAttachActorItems();
		if (attachActorItems == null || attachActorItems.Count == 0)
		{
			return true;
		}
		bool result = true;
		for (int num = attachActorItems.Count - 1; num >= 0; num--)
		{
			AttachActorItem attachActorItem = attachActorItems[num];
			if (attachActorItem.DetachType == EDetachType.EntityDestroy)
			{
				AActor? actor = attachActorItem.Actor;
				if (actor != null && ((UnrealObject)actor).IsValid() && !DetachActorByEntity(attachActorItem.Actor, "AttachToActorController.DetachActorsBeforeDestroyEntity", handle.Id, destroy: true, (EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1))
				{
					result = false;
				}
			}
		}
		return result;
	}

	public bool DetachActorsAfterDestroyEntity(int entityId)
	{
		AttachActorEntry attachActorEntry = AttachToActorModel.Instance.GetAttachActorEntry(entityId);
		if (attachActorEntry == null)
		{
			return true;
		}
		IReadOnlyList<AttachActorItem> attachActorItems = attachActorEntry.GetAttachActorItems();
		if (attachActorItems == null || attachActorItems.Count == 0)
		{
			return true;
		}
		bool result = true;
		for (int num = attachActorItems.Count - 1; num >= 0; num--)
		{
			AttachActorItem attachActorItem = attachActorItems[num];
			if (attachActorItem.DetachType == EDetachType.ManualDestroy)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("EntityId", entityId);
				buffer[1] = ("ActorName", attachActorItem.Name);
				buffer[2] = ("ParentActorName", attachActorItem.ParentActorName);
				buffer[3] = ("Reason", attachActorItem.Reason);
				instance.Error((ELogModule)9, (ELogAuthor)3, "AttachActor: 存在未类型为ManualDestroy未Detach的Actor", (ReadOnlySpan<(string, object)>)buffer);
				AActor? actor = attachActorItem.Actor;
				if (actor != null && ((UnrealObject)actor).IsValid() && !DetachActorByEntity(attachActorItem.Actor, "AttachToActorController.DetachActorsAfterDestroyEntity", entityId, destroy: true, (EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1))
				{
					result = false;
				}
			}
		}
		return result;
	}

	public bool CheckAttachError(int entityId)
	{
		AttachToActorModel instance = AttachToActorModel.Instance;
		AttachActorEntry attachActorEntry = instance.GetAttachActorEntry(entityId);
		if (attachActorEntry == null)
		{
			return true;
		}
		IReadOnlyList<AttachActorItem> attachActorItems = attachActorEntry.GetAttachActorItems();
		if (attachActorItems == null || attachActorItems.Count == 0)
		{
			return true;
		}
		int count = attachActorItems.Count;
		bool result = true;
		for (int num = count - 1; num >= 0; num--)
		{
			AttachActorItem attachActorItem = attachActorItems[num];
			result = false;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("EntityId", entityId);
			buffer[1] = ("ActorName", attachActorItem.Name);
			buffer[2] = ("ParentActorName", attachActorItem.ParentActorName);
			buffer[3] = ("Reason", attachActorItem.Reason);
			instance2.Error((ELogModule)9, (ELogAuthor)3, "AttachActor: Attach的Actor没有删除", (ReadOnlySpan<(string, object)>)buffer);
			AActor? actor = attachActorItem.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				DetachActorByEntity(attachActorItem.Actor, "AttachToActorController.CheckAttachError", attachActorItem.EntityId, destroy: true, (EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			}
		}
		instance.ClearActorsByEntity(entityId);
		return result;
	}

	private bool TryAttachToActor(AActor actor, AActor parentActor, Nullable socketName, EAttachmentRule locationRule, EAttachmentRule rotationRule, EAttachmentRule scaleRule, bool bWeldSimulatedBodies, bool ignoreTargetLocationX, bool ignoreTargetLocationY, bool ignoreTargetLocationZ)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (HasLocationAxisFilter(ignoreTargetLocationX, ignoreTargetLocationY, ignoreTargetLocationZ))
		{
			FName val = socketName ?? FName.NAME_None;
			return UKuroAttachLibrary.KuroAttachToActorWithLocationAxisFilter(actor, parentActor, ref val, locationRule, rotationRule, scaleRule, bWeldSimulatedBodies, ignoreTargetLocationX, ignoreTargetLocationY, ignoreTargetLocationZ);
		}
		ClearLocationAxisFilteredAttach(actor);
		actor.K2_AttachToActor(parentActor, socketName ?? FName.NAME_None, locationRule, rotationRule, scaleRule, bWeldSimulatedBodies, true);
		return true;
	}

	private bool TryAttachToComponent(AActor actor, USceneComponent parentComponent, Nullable socketName, EAttachmentRule locationRule, EAttachmentRule rotationRule, EAttachmentRule scaleRule, bool bWeldSimulatedBodies, bool ignoreTargetLocationX, bool ignoreTargetLocationY, bool ignoreTargetLocationZ)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (HasLocationAxisFilter(ignoreTargetLocationX, ignoreTargetLocationY, ignoreTargetLocationZ))
		{
			FName val = socketName ?? FName.NAME_None;
			return UKuroAttachLibrary.KuroAttachToComponentWithLocationAxisFilter(actor, parentComponent, ref val, locationRule, rotationRule, scaleRule, bWeldSimulatedBodies, ignoreTargetLocationX, ignoreTargetLocationY, ignoreTargetLocationZ);
		}
		ClearLocationAxisFilteredAttach(actor);
		actor.K2_AttachToComponent(parentComponent, socketName ?? FName.NAME_None, locationRule, rotationRule, scaleRule, bWeldSimulatedBodies, true);
		return true;
	}

	private bool HasLocationAxisFilter(bool ignoreTargetLocationX, bool ignoreTargetLocationY, bool ignoreTargetLocationZ)
	{
		return ignoreTargetLocationX | ignoreTargetLocationY | ignoreTargetLocationZ;
	}

	private void RemoveEntityActorAfterAttachFailed(AttachToActorModel attachToActorModel, int entityId, AActor actor, string reason)
	{
		ClearLocationAxisFilteredAttach(actor);
		attachToActorModel.RemoveEntityActor(entityId, actor, reason + " AttachFailed");
	}

	private void ClearLocationAxisFilteredAttach(AActor actor)
	{
		UKuroAttachLibrary.ClearKuroLocationAxisFilteredAttach(actor);
	}

	public static AttachToActorController GetOrCreateInstance()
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
		_Instance = new AttachToActorController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AttachToActorController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
