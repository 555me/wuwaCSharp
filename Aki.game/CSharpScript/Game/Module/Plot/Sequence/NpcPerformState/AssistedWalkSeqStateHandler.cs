using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Data.Level.AssistedWalk;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.AssistedWalk;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.AttachMove;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.NpcPerformState;

public class AssistedWalkSeqStateHandler : SeqNpcPerformStateHandler
{
	public override ENpcGroupPerformType PerformType => (ENpcGroupPerformType)6;

	public override ENpcRelationType RelationType => ENpcRelationType.AssistedWalk;

	public override NpcRelation? Capture(string key)
	{
		AttachMoveRelation relation = AttachMoveUtils.Instance.GetRelation(key);
		if (relation == null)
		{
			return null;
		}
		return new AssistedWalkSeqRelation
		{
			Key = key,
			LeaderEntityId = relation.LeaderEntityId,
			FollowerEntityId = relation.FollowerEntityId
		};
	}

	public override void Restore(NpcRelation relation, string reason)
	{
		AssistedWalkSeqRelation assistedWalkSeqRelation = relation as AssistedWalkSeqRelation;
		Entity val = EntitySystem.Instance.Get(assistedWalkSeqRelation.LeaderEntityId);
		Entity val2 = EntitySystem.Instance.Get(assistedWalkSeqRelation.FollowerEntityId);
		CharacterActorComponent characterActorComponent = ((val != null) ? val.GetComponent<CharacterActorComponent>() : null);
		BaseActorComponent baseActorComponent = ((val2 != null) ? val2.GetComponent<BaseActorComponent>() : null);
		BaseMoveComponent baseMoveComponent = ((val2 != null) ? val2.GetComponent<BaseMoveComponent>() : null);
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || baseActorComponent == null || !((EntityComponent)baseActorComponent).Valid || baseMoveComponent == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("Key", assistedWalkSeqRelation.Key);
			buffer[1] = ("LeaderEntityId", assistedWalkSeqRelation.LeaderEntityId);
			buffer[2] = ("FollowerEntityId", assistedWalkSeqRelation.FollowerEntityId);
			buffer[3] = ("LeaderValid", (characterActorComponent != null) ? new bool?(((EntityComponent)characterActorComponent).Valid) : ((bool?)null));
			buffer[4] = ("FollowerValid", (baseActorComponent != null) ? new bool?(((EntityComponent)baseActorComponent).Valid) : ((bool?)null));
			buffer[5] = ("FollowerMoveComp", baseMoveComponent != null);
			instance.Error((ELogModule)112, (ELogAuthor)75, "[SeqNpcPerformState] 搀扶恢复失败：Leader / Follower 组件无效", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			StartAssistedWalkImmediate(assistedWalkSeqRelation.Key, characterActorComponent, baseActorComponent, baseMoveComponent, reason);
		}
	}

	private void StartAssistedWalkImmediate(string key, CharacterActorComponent leader, BaseActorComponent followerActor, BaseMoveComponent followerMoveComp, string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("Key", key);
		buffer[1] = ("Leader", ((ObjectBase)(((EntityComponent)leader).Entity?)).Id);
		buffer[2] = ("Follower", ((ObjectBase)(((EntityComponent)followerActor).Entity?)).Id);
		buffer[3] = ("Reason", reason);
		instance.Info((ELogModule)83, (ELogAuthor)75, "[AttachMove][AssistedWalk] RequestStartImmediate", (ReadOnlySpan<(string, object)>)buffer);
		int leaderId = ((ObjectBase)(((EntityComponent)leader).Entity?)).Id ?? 0;
		int followerId = ((ObjectBase)(((EntityComponent)followerActor).Entity?)).Id ?? 0;
		AttachMoveUtils.Instance.DeduplicateRelations(key, leaderId, followerId, "[AttachMove][AssistedWalk][Immediate]");
		BP_AssistedWalkConfig_C bP_AssistedWalkConfig_C = ResourceSystem.Instance.Load<BP_AssistedWalkConfig_C>("/Game/Aki/Data/Level/AssistedWalk/DA_DefaultAssistedWalkConfig.DA_DefaultAssistedWalkConfig", "js_undefined");
		if (bP_AssistedWalkConfig_C == null || !((UnrealObject)bP_AssistedWalkConfig_C).IsValid())
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)75, "[AttachMove][AssistedWalk][Immediate] 获取搀扶配置DA失败", new ReadOnlySpan<(string, object)>(("DaPath", (object)"/Game/Aki/Data/Level/AssistedWalk/DA_DefaultAssistedWalkConfig.DA_DefaultAssistedWalkConfig")));
			return;
		}
		AssistedWalkParams assistedWalkParams = new AssistedWalkParams(bP_AssistedWalkConfig_C);
		AssistedWalkUtils.Instance.SendHoldHandRequest(leader, followerActor, EHandType.Right, isHold: true);
		TeleportFollowerToAttachPose(leader, followerActor, assistedWalkParams.AttachSocket, assistedWalkParams.StartTransform);
		bool exited = false;
		AssistedWalkUtils.Instance.StartAssistedWalkBoth(leader, followerMoveComp, bP_AssistedWalkConfig_C, waitAnim: false, (bool isLeader) =>
		{
			if (!exited)
			{
				exited = true;
				if (isLeader)
				{
					followerMoveComp.MoveController?.StopAssistedWalk();
				}
				else
				{
					leader.MoveComp?.MoveController?.StopAssistedWalk();
				}
				AssistedWalkUtils.Instance.PushOutLeader(leader, followerActor);
				AttachMoveUtils.Instance.DeleteRelation(key, "底层 endCallback 自然结束(Immediate)");
			}
		});
		AttachMoveUtils.Instance.AddRelation(key, leader, followerActor, followerMoveComp, () =>
		{
			leader.MoveComp?.MoveController?.StopAssistedWalk();
			followerMoveComp.MoveController?.StopAssistedWalk();
		});
	}

	private void TeleportFollowerToAttachPose(CharacterActorComponent leader, BaseActorComponent followerActor, string socket, Transform attachTransform)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter actor = leader.Actor;
		USkeletalMeshComponent val = ((actor != null) ? ((ACharacter)actor).Mesh : null);
		if (val == null || !((UnrealObject)val).IsValid() || socket.Length < 1)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Socket", socket);
			buffer[1] = ("LeaderPbId", leader.CreatureData.GetPbDataId());
			instance.Error((ELogModule)83, (ELogAuthor)75, "[AttachMove][AssistedWalk][Immediate] 瞬移 Follower 失败：Leader Mesh / Socket 无效", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		FName val2 = new FName(socket);
		FTransformDouble val3 = ((USceneComponent)val).D_GetSocketTransform(val2, (ERelativeTransformSpace)1);
		FTransformDouble val4 = attachTransform.ToUeTransform();
		FTransformDouble val5 = UKismetMathLibrary.D_ComposeTransforms(ref val4, ref val3);
		Transform val6 = Transform.Create((ITransform)(object)leader.ActorTransform);
		val4 = val6.ToUeTransform();
		FTransformDouble val7 = UKismetMathLibrary.D_ComposeTransforms(ref val5, ref val4);
		FQuat rotation = val7.GetRotation();
		FRotator rotation2 = UKismetMathLibrary.Quat_Rotator(ref rotation);
		followerActor.SetActorLocationAndRotation(val7.GetTranslation(), rotation2, "AssistedWalk.ImmediateTeleport");
		SyncNpcLocationToServer(followerActor);
	}

	private void SyncNpcLocationToServer(BaseActorComponent followerActor)
	{
		int? num = ((ObjectBase)(((EntityComponent)followerActor).Entity?)).Id;
		if (num.HasValue && WorldFunctionLibrary.GetEntityTypeByEntity(num.Value) == 1)
		{
			EntitySimplyMoveInfoPackagePush val = EntitySimplyMoveInfoPackagePush.Create();
			EntitySimplyMoveInfo val2 = EntitySimplyMoveInfo.Create();
			val2.EntityId = MathUtils.Instance.NumberToLong(followerActor.CreatureData.GetCreatureDataId());
			val2.Location = followerActor.ActorLocationProxy.ToProtocolVector();
			val2.Rotation = followerActor.ActorRotationProxy.ToProtocolRotator();
			val.MoveInfos.Add(val2);
			Net.Instance.Send((EPushMessageId)23337, (IMessage)(object)val);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("实体ID", val2.EntityId);
			buffer[1] = ("X", val2.Location.X);
			buffer[2] = ("Y", val2.Location.Y);
			buffer[3] = ("Z", val2.Location.Z);
			instance.Info((ELogModule)83, (ELogAuthor)75, "[AttachMove][AssistedWalk][Immediate] 向服务器同步NPC位置", (ReadOnlySpan<(string, object)>)buffer);
		}
	}
}
