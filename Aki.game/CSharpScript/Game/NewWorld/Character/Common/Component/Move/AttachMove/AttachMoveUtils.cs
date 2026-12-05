using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Level.AttachMove;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.AttachMove;

public class AttachMoveUtils : Singleton
{
	private readonly Dictionary<string, AttachMoveRelation> Relations;

	private static AttachMoveUtils? _instance;

	public static AttachMoveUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new AttachMoveUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public AttachMoveUtils()
	{
		Relations = new Dictionary<string, AttachMoveRelation>();
	}

	public AttachMoveRelation? GetRelation(string key)
	{
		Relations.TryGetValue(key, out AttachMoveRelation value);
		return value;
	}

	public AttachMoveRelation? GetRelationByEntityId(int entityId)
	{
		if (entityId <= 0)
		{
			return null;
		}
		foreach (AttachMoveRelation value in Relations.Values)
		{
			if (value.LeaderEntityId == entityId || value.FollowerEntityId == entityId)
			{
				return value;
			}
		}
		return null;
	}

	public AttachMoveRelation AddRelation(string key, CharacterActorComponent leader, BaseActorComponent followerActor, BaseMoveComponent followerMoveComp, Action? stopFn = null)
	{
		AttachMoveRelation attachMoveRelation = new AttachMoveRelation();
		attachMoveRelation.Key = key;
		attachMoveRelation.Leader = leader;
		attachMoveRelation.FollowerActor = followerActor;
		attachMoveRelation.FollowerMoveComp = followerMoveComp;
		attachMoveRelation.LeaderEntityId = ((ObjectBase)(((EntityComponent)leader).Entity?)).Id ?? 0;
		attachMoveRelation.FollowerEntityId = ((ObjectBase)(((EntityComponent)followerActor).Entity?)).Id ?? 0;
		attachMoveRelation.StopFn = stopFn;
		Relations[key] = attachMoveRelation;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Key", key);
		buffer[1] = ("Leader", attachMoveRelation.LeaderEntityId);
		buffer[2] = ("Follower", attachMoveRelation.FollowerEntityId);
		instance.Info((ELogModule)83, (ELogAuthor)43, "[AttachMove] AddRelation", (ReadOnlySpan<(string, object)>)buffer);
		return attachMoveRelation;
	}

	public void DeleteRelation(string key, string reason)
	{
		Relations.TryGetValue(key, out AttachMoveRelation value);
		if (value != null)
		{
			Relations.Remove(key);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", key);
			buffer[1] = ("Reason", reason);
			instance.Info((ELogModule)83, (ELogAuthor)43, "[AttachMove] DeleteRelation", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void DeduplicateRelations(string key, int leaderId, int followerId, string reason)
	{
		if (Relations.ContainsKey(key))
		{
			RequestStop(key, reason + ": 同 Key 重复添加");
		}
		AttachMoveRelation relationByEntityId = GetRelationByEntityId(leaderId);
		if (relationByEntityId != null && relationByEntityId.Key != key)
		{
			RequestStop(relationByEntityId.Key, reason + ": Leader 已在依附移动中重复添加");
		}
		AttachMoveRelation relationByEntityId2 = GetRelationByEntityId(followerId);
		if (relationByEntityId2 != null && relationByEntityId2.Key != key)
		{
			RequestStop(relationByEntityId2.Key, reason + ": Follower 已在依附移动中重复添加");
		}
	}

	public void RequestStartAttachMove(string key, CharacterActorComponent leader, BaseActorComponent followerActor, BaseMoveComponent followerMoveComp, string daPath, string reason = "")
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("Key", key);
		buffer[1] = ("Leader", ((ObjectBase)(((EntityComponent)leader).Entity?)).Id);
		buffer[2] = ("Follower", ((ObjectBase)(((EntityComponent)followerActor).Entity?)).Id);
		buffer[3] = ("Reason", reason);
		instance.Info((ELogModule)83, (ELogAuthor)43, "[AttachMove] RequestStart", (ReadOnlySpan<(string, object)>)buffer);
		int leaderId = ((ObjectBase)(((EntityComponent)leader).Entity?)).Id ?? 0;
		int followerId = ((ObjectBase)(((EntityComponent)followerActor).Entity?)).Id ?? 0;
		DeduplicateRelations(key, leaderId, followerId, reason);
		BP_AttachMoveConfig_C bP_AttachMoveConfig_C = LoadConfigDataAsset(((EntityComponent)leader).Entity, daPath);
		if (bP_AttachMoveConfig_C != null)
		{
			followerMoveComp.MoveController?.StartAttachMoveWithData(leader, bP_AttachMoveConfig_C, () =>
			{
				DeleteRelation(key, "底层 endCallback 自然结束");
			});
			AddRelation(key, leader, followerActor, followerMoveComp, () =>
			{
				followerMoveComp.MoveController?.StopAttachMove();
			});
		}
	}

	public void RequestStop(string key, string reason = "")
	{
		Relations.TryGetValue(key, out AttachMoveRelation value);
		if (value == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", key);
			buffer[1] = ("Reason", reason);
			instance.Warn((ELogModule)83, (ELogAuthor)43, "[AttachMove] RequestStop key 不存在", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Key", key);
			buffer2[1] = ("Reason", reason);
			instance2.Info((ELogModule)83, (ELogAuthor)43, "[AttachMove] RequestStop", (ReadOnlySpan<(string, object)>)buffer2);
			value.StopFn?.Invoke();
			DeleteRelation(key, reason);
		}
	}

	public BP_AttachMoveConfig_C? LoadConfigDataAsset(Entity? entity, string daPath)
	{
		BP_AttachMoveConfig_C bP_AttachMoveConfig_C = ResourceSystem.Instance.Load<BP_AttachMoveConfig_C>(daPath, "js_undefined");
		if (bP_AttachMoveConfig_C == null || !((UnrealObject)bP_AttachMoveConfig_C).IsValid())
		{
			CharacterActorComponent characterActorComponent = ((entity != null) ? entity.GetComponent<CharacterActorComponent>() : null);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("DaPath", daPath);
			buffer[1] = ("PbDataId", characterActorComponent?.CreatureData.GetPbDataId());
			instance.Error((ELogModule)83, (ELogAuthor)43, "[AttachMove] 获取配置DA失败", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return bP_AttachMoveConfig_C;
	}

	public (Transform Transform, float TurnAngle)? PreviewLeaderTransform(CharacterActorComponent leader, BaseActorComponent npc, string socket, Transform transfrom)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter actor = leader.Actor;
		USkeletalMeshComponent val = ((actor != null) ? ((ACharacter)actor).Mesh : null);
		if (actor == null || !((UnrealObject)actor).IsValid() || val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)43, "[AttachMove] Preview 失败：Leader Actor/Mesh 无效", new ReadOnlySpan<(string, object)>(("LeaderPbId", (object)leader.CreatureData.GetPbDataId())));
			return null;
		}
		if (socket.Length < 1)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)43, "[AttachMove] Preview 失败：DA AttachSocket 为空", new ReadOnlySpan<(string, object)>(("LeaderPbId", (object)leader.CreatureData.GetPbDataId())));
			return null;
		}
		FName val2 = new FName(socket);
		FTransformDouble val3 = ((USceneComponent)val).D_GetSocketTransform(val2, (ERelativeTransformSpace)1);
		FTransformDouble val4 = transfrom.ToUeTransform();
		FTransformDouble val5 = UKismetMathLibrary.D_ComposeTransforms(ref val4, ref val3);
		FTransformDouble val6 = UKismetMathLibrary.D_InvertTransform(ref val5);
		Transform val7 = Transform.Create((ITransform)(object)npc.ActorTransform);
		val4 = val7.ToUeTransform();
		FTransformDouble val8 = UKismetMathLibrary.D_ComposeTransforms(ref val6, ref val4);
		Transform item = Transform.Create((ITransform)(object)val8);
		FQuat rotation = val8.GetRotation();
		FRotator val9 = UKismetMathLibrary.Quat_Rotator(ref rotation);
		rotation = val7.GetRotation().ToUeQuat();
		FRotator val10 = UKismetMathLibrary.Quat_Rotator(ref rotation);
		float item2 = val9.Yaw - val10.Yaw;
		return (item, item2);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		AttachMoveUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static AttachMoveUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
