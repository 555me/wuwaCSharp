using System;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Level.AssistedWalk;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.AttachMove;
using CSharpScript.Game.Utils;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.AssistedWalk;

public class AssistedWalkUtils : Singleton
{
	private readonly Vector TmpVector;

	private static AssistedWalkUtils? _instance;

	public static AssistedWalkUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new AssistedWalkUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public AssistedWalkUtils()
	{
		TmpVector = Vector.Create();
	}

	public bool ArePartnerComponentsAlive(string logTag, CharacterActorComponent? actorComp, params bool[] validFlags)
	{
		for (int i = 0; i < validFlags.Length; i++)
		{
			if (!validFlags[i])
			{
				return false;
			}
		}
		return true;
	}

	public SightLockMode SaveAndDisableSightLockMode(CharacterActorComponent? actorComp)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		if (actorComp == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter actor = actorComp.Actor;
			if (actor == null)
			{
				obj = null;
			}
			else
			{
				USkeletalMeshComponent mesh = ((ACharacter)actor).Mesh;
				obj = ((mesh != null) ? mesh.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE) : null);
			}
		}
		UKuroAnimInstanceChar val = (UKuroAnimInstanceChar)((obj is UKuroAnimInstanceChar) ? obj : null);
		if (val != null)
		{
			SightLockMode sightLockMode = val.SightLockMode;
			val.SightLockMode = (SightLockMode)0;
			return sightLockMode;
		}
		return (SightLockMode)0;
	}

	public void RestoreSightLockMode(CharacterActorComponent? actorComp, SightLockMode savedMode = (SightLockMode)0)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		if (actorComp == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter actor = actorComp.Actor;
			if (actor == null)
			{
				obj = null;
			}
			else
			{
				USkeletalMeshComponent mesh = ((ACharacter)actor).Mesh;
				obj = ((mesh != null) ? mesh.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE) : null);
			}
		}
		UKuroAnimInstanceChar val = (UKuroAnimInstanceChar)((obj is UKuroAnimInstanceChar) ? obj : null);
		if (val != null)
		{
			val.SightLockMode = savedMode;
		}
	}

	public void RequestStartAssistedWalk(string key, CharacterActorComponent leader, BaseActorComponent followerActor, BaseMoveComponent followerMoveComp, string daPath, bool waitAnim, string reason = "", EHandType leaderHandType = EHandType.Right)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("Key", key);
		buffer[1] = ("Leader", ((ObjectBase)(((EntityComponent)leader).Entity?)).Id);
		buffer[2] = ("Follower", ((ObjectBase)(((EntityComponent)followerActor).Entity?)).Id);
		buffer[3] = ("Reason", reason);
		instance.Info((ELogModule)83, (ELogAuthor)43, "[AttachMove][AssistedWalk] RequestStart", (ReadOnlySpan<(string, object)>)buffer);
		int leaderId = ((ObjectBase)(((EntityComponent)leader).Entity?)).Id ?? 0;
		int followerId = ((ObjectBase)(((EntityComponent)followerActor).Entity?)).Id ?? 0;
		AttachMoveUtils.Instance.DeduplicateRelations(key, leaderId, followerId, "[AttachMove][AssistedWalk]");
		SendHoldHandRequest(leader, followerActor, leaderHandType, isHold: true);
		StartAssistedWalkWithPrePosition(leader, followerActor, followerMoveComp, daPath, waitAnim, () =>
		{
			AttachMoveUtils.Instance.DeleteRelation(key, "底层 endCallback 自然结束");
		});
		AttachMoveUtils.Instance.AddRelation(key, leader, followerActor, followerMoveComp, () =>
		{
			leader.MoveComp?.MoveController?.StopAssistedWalk();
			followerMoveComp.MoveController?.StopAssistedWalk();
		});
	}

	public void RequestStopAssistedWalk(string key, string reason = "", EHandType leaderHandType = EHandType.Right)
	{
		AttachMoveRelation relation = AttachMoveUtils.Instance.GetRelation(key);
		if (relation?.Leader != null && relation.FollowerActor != null)
		{
			SendHoldHandRequest(relation.Leader, relation.FollowerActor, leaderHandType, isHold: false);
		}
		AttachMoveUtils.Instance.RequestStop(key, reason);
	}

	public AttachMoveRelation? GetRelation(string key)
	{
		return AttachMoveUtils.Instance.GetRelation(key);
	}

	public AttachMoveRelation? GetRelationByEntityId(int entityId)
	{
		return AttachMoveUtils.Instance.GetRelationByEntityId(entityId);
	}

	public void SendHoldHandRequest(CharacterActorComponent leader, BaseActorComponent follower, EHandType leaderHandType, bool isHold)
	{
		HoldHandRequest val = HoldHandRequest.Create();
		val.HostPlayerId = CreatureModel.Instance.GetWorldOwner();
		val.EntityId = leader.CreatureData.GetCreatureDataId();
		val.TargetEntityId = follower.CreatureData.GetCreatureDataId();
		val.HandType = (int)leaderHandType;
		val.IsHold = isHold;
		val.ActionType = 1;
		Net.Instance.Call((ERequestMessageId)15637, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? _, CallbackStatus? _) =>
		{
		}), 0);
	}

	private void StartAssistedWalkWithPrePosition(CharacterActorComponent leader, BaseActorComponent followerActor, BaseMoveComponent followerMoveComp, string daPath, bool waitAnim, Action? endCallback = null)
	{
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		Entity entity = ((EntityComponent)leader).Entity;
		CharacterCustomActionComponent leaderActComp = ((entity != null) ? entity.GetComponent<CharacterCustomActionComponent>() : null);
		if (leader.MoveComp?.MoveController == null || leaderActComp == null)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)43, "[AttachMove][AssistedWalk] 前置编排缺少 Leader Move/Action 组件", new ReadOnlySpan<(string, object)>(("DaPath", (object)daPath)));
			return;
		}
		BP_AssistedWalkConfig_C data = ResourceSystem.Instance.Load<BP_AssistedWalkConfig_C>(daPath, "js_undefined");
		BP_AssistedWalkConfig_C bP_AssistedWalkConfig_C = data;
		if (bP_AssistedWalkConfig_C == null || !((UnrealObject)bP_AssistedWalkConfig_C).IsValid())
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)43, "[AttachMove][AssistedWalk] 获取搀扶配置DA失败", new ReadOnlySpan<(string, object)>(("DaPath", (object)daPath)));
			return;
		}
		AssistedWalkParams @params = new AssistedWalkParams(data);
		(Transform, float)? tuple = AttachMoveUtils.Instance.PreviewLeaderTransform(leader, followerActor, @params.AttachSocket, @params.StartTransform);
		if (!tuple.HasValue)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)43, "[AttachMove][AssistedWalk] 反推 Leader 站位失败，跳过预移动直接启动", new ReadOnlySpan<(string, object)>(("DaPath", (object)daPath)));
			bool exited = false;
			StartAssistedWalkBoth(leader, followerMoveComp, data, waitAnim, (bool isLeader) =>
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
					PushOutLeader(leader, followerActor);
					endCallback?.Invoke();
				}
			});
			return;
		}
		TmpVector.DeepCopy(tuple.Value.Item1.GetLocation());
		TmpVector.Z = leader.ActorLocationProxy.Z;
		if (data.Debug)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, TmpVector.ToUeVector(false), 30f, 10, (Nullable)ColorUtils.LinearRed, 5f, 0f);
		}
		_ = tuple.Value;
		leaderActComp.AddCustomSetPlayerControl(forbid: true);
		leaderActComp.AddCustomSetCollision(followerActor, ignore: true);
		leaderActComp.AddCustomMoveToLocation(TmpVector, () =>
		{
			double angle = CalculateFaceToFollowerTurnAngle(@params.StartTransform.GetLocation());
			leaderActComp.AddCustomSetTurnToTarget(followerActor, angle, ECustomSetRotationType.FaceToTarget, () =>
			{
				bool exited2 = false;
				StartAssistedWalkBoth(leader, followerMoveComp, data, waitAnim, (bool isLeader) =>
				{
					if (!exited2)
					{
						exited2 = true;
						if (isLeader)
						{
							followerMoveComp.MoveController?.StopAssistedWalk();
						}
						else
						{
							leader.MoveComp?.MoveController?.StopAssistedWalk();
						}
						PushOutLeader(leader, followerActor);
						Entity entity2 = ((EntityComponent)leader).Entity;
						CharacterCustomActionComponent characterCustomActionComponent = ((entity2 != null) ? entity2.GetComponent<CharacterCustomActionComponent>() : null);
						AActor? owner = followerActor.Owner;
						if (owner != null && ((UnrealObject)owner).IsValid())
						{
							characterCustomActionComponent?.AddCustomSetCollision(followerActor, ignore: false);
						}
						endCallback?.Invoke();
					}
				});
			});
		});
	}

	private double CalculateFaceToFollowerTurnAngle(Vector localOffset)
	{
		if (localOffset.X == 0.0 && localOffset.Y == 0.0)
		{
			return 0.0;
		}
		return MathUtils.Instance.WrapAngle(Math.Atan2(localOffset.Y, 0.0 - localOffset.X) * 57.295780181884766);
	}

	public void StartAssistedWalkBoth(CharacterActorComponent leader, BaseMoveComponent followerMoveComp, BP_AssistedWalkConfig_C data, bool waitAnim, Action<bool>? endCallback = null)
	{
		leader.MoveComp?.MoveController.StartLeaderAssistedWalkWithData(data, (endCallback != null) ? ((Action)(() =>
		{
			endCallback(obj: true);
		})) : null, waitAnim);
		followerMoveComp.MoveController.StartAssistedWalkWithData(leader, data, (endCallback != null) ? ((Action)(() =>
		{
			endCallback(obj: false);
		})) : null, waitAnim);
	}

	public void PushOutLeader(CharacterActorComponent leader, BaseActorComponent followerActor)
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter actor = leader.Actor;
		UCapsuleComponent val = ((actor != null) ? ((ACharacter)actor).CapsuleComponent : null);
		AActor? owner = followerActor.Owner;
		AActor? obj = ((owner is ACharacter) ? owner : null);
		UCapsuleComponent val2 = ((obj != null) ? ((ACharacter)obj).CapsuleComponent : null);
		if (val == null || !((UnrealObject)val).IsValid() || val2 == null || !((UnrealObject)val2).IsValid())
		{
			return;
		}
		float scaledCapsuleRadius = val.GetScaledCapsuleRadius();
		float scaledCapsuleRadius2 = val2.GetScaledCapsuleRadius();
		float num = scaledCapsuleRadius + scaledCapsuleRadius2;
		Vector actorLocationProxy = leader.ActorLocationProxy;
		Vector actorLocationProxy2 = followerActor.ActorLocationProxy;
		double num2 = Vector.Dist2D(actorLocationProxy, actorLocationProxy2);
		if (!(num2 >= (double)num))
		{
			double num3 = (double)num - num2 + 1.0;
			Vector tmpVector = TmpVector;
			actorLocationProxy.Subtraction(actorLocationProxy2, tmpVector);
			tmpVector.Z = 0.0;
			if (!tmpVector.Normalize(9.99999993922529E-09))
			{
				tmpVector.Set(1.0, 0.0, 0.0);
			}
			tmpVector.MultiplyEqual(num3);
			tmpVector.AdditionEqual(actorLocationProxy);
			leader.SetActorLocation(tmpVector.ToUeVector(false), "AssistedWalk.ExitPushOut", sweep: false);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		AssistedWalkUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static AssistedWalkUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
