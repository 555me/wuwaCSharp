using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Module.MonsterGroup;

public class MonsterGroupEcologyInfo
{
	private const float TARGET_END_DISTANCE = 30f;

	private const float TARGET_RETURN_TIMEOUT_FAILED = 3f;

	private const float SET_ACTOR_ROTATION = 200f;

	public readonly int GroupId;

	public Dictionary<int, MonsterEcologyInfo> GroupInfo = new Dictionary<int, MonsterEcologyInfo>();

	private int CaptainId = -1;

	private int LeaderPbDataId;

	private bool InGroupEcologyPerform;

	private readonly Vector TmpMemberTargetLocation = Vector.Create();

	private readonly Rotator TmpMemberTargetRotation = Rotator.Create();

	private readonly Quat TmpCaptainQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public int GroupMemberCount => GroupInfo.Count;

	public MonsterEcologyInfo? CaptainInfo
	{
		get
		{
			GroupInfo.TryGetValue(CaptainId, out MonsterEcologyInfo value);
			return value;
		}
	}

	public MonsterGroupEcologyInfo(int groupId)
	{
		GroupId = groupId;
	}

	public bool Init(GroupAiComponent groupComp, IReadOnlyList<int> initialPbDataIds)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)groupComp.Option.Type != 2)
		{
			return true;
		}
		IGroupAiMode option = groupComp.Option;
		LeaderPbDataId = ((IGroupAiMonsterEcology)((option is IGroupAiMonsterEcology) ? option : null)).Leader;
		foreach (int initialPbDataId in initialPbDataIds)
		{
			TryAddMember(initialPbDataId);
		}
		return GroupInfo.Count > 0;
	}

	public bool TryAddMember(int pbDataId)
	{
		CharacterActorComponent characterActorComponent = TryResolveActorComp(pbDataId);
		if (characterActorComponent == null)
		{
			return false;
		}
		int id = ((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id;
		if (GroupInfo.ContainsKey(id))
		{
			return false;
		}
		bool flag = pbDataId == LeaderPbDataId;
		MonsterEcologyInfo value = new MonsterEcologyInfo(pbDataId, characterActorComponent, this, flag);
		GroupInfo[id] = value;
		if (flag)
		{
			CaptainId = id;
		}
		return true;
	}

	public bool HasMemberByPbDataId(int pbDataId)
	{
		foreach (KeyValuePair<int, MonsterEcologyInfo> item in GroupInfo)
		{
			if (item.Value.PbDataId == pbDataId)
			{
				return true;
			}
		}
		return false;
	}

	public bool RemoveMemberByEntityId(int entityId)
	{
		if (!GroupInfo.TryGetValue(entityId, out MonsterEcologyInfo value))
		{
			return false;
		}
		bool num = value.IsCaptain || CaptainId == entityId;
		GroupInfo.Remove(entityId);
		if (num)
		{
			CaptainId = -1;
		}
		return true;
	}

	public void CheckMembersValid()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, MonsterEcologyInfo> item in GroupInfo)
		{
			MonsterEcologyInfo value = item.Value;
			if (value.ActorComp == null || !((EntityComponent)value.ActorComp).Valid || value.MoveComp == null || !((EntityComponent)value.MoveComp).Valid)
			{
				list.Add(value.EntityId);
			}
		}
		foreach (int item2 in list)
		{
			RemoveMemberByEntityId(item2);
		}
	}

	public bool HasAnyInState(EGroupEcologyState state)
	{
		foreach (KeyValuePair<int, MonsterEcologyInfo> item in GroupInfo)
		{
			if (item.Value.GroupEcologyState == state)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAllInState(EGroupEcologyState state)
	{
		if (GroupInfo.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<int, MonsterEcologyInfo> item in GroupInfo)
		{
			if (item.Value.GroupEcologyState != state)
			{
				return false;
			}
		}
		return true;
	}

	public void Tick()
	{
		if (InGroupEcologyPerform && !IsAllInState(EGroupEcologyState.Ecology))
		{
			InGroupEcologyPerform = false;
			foreach (KeyValuePair<int, MonsterEcologyInfo> item in GroupInfo)
			{
				MonsterEcologyInfo value = item.Value;
				if (value.GroupEcologyState == EGroupEcologyState.Ecology)
				{
					value.GroupEcologyState = EGroupEcologyState.Ready;
				}
			}
		}
		if (HasAnyInState(EGroupEcologyState.Ready))
		{
			MoveAllReadyMembersToTarget();
		}
		if (!InGroupEcologyPerform && IsAllInState(EGroupEcologyState.Ecology))
		{
			InGroupEcologyPerform = true;
			OnGroupEcologyPerform();
		}
	}

	protected virtual void OnGroupEcologyPerform()
	{
		foreach (KeyValuePair<int, MonsterEcologyInfo> item in GroupInfo)
		{
			item.Value.GroupAiComp?.RunEcologyAction();
		}
	}

	protected virtual Vector? GetMemberTargetLocation(MonsterEcologyInfo info)
	{
		CharacterActorComponent characterActorComponent = CaptainInfo?.ActorComp;
		if (characterActorComponent == null)
		{
			return null;
		}
		Transform val = info.GroupAiComp?.GetEcologyRelativeTransform();
		if (val == null)
		{
			return null;
		}
		TmpCaptainQuat.FromUeQuat(characterActorComponent.ActorRotationProxy.Quaternion((Quat)null));
		TmpCaptainQuat.RotateVector(val.GetLocation(), TmpMemberTargetLocation);
		TmpMemberTargetLocation.AdditionEqual(characterActorComponent.ActorLocationProxy);
		return TmpMemberTargetLocation;
	}

	protected virtual Rotator? GetMemberTargetRotation(MonsterEcologyInfo info)
	{
		Transform val = info.GroupAiComp?.GetEcologyRelativeTransform();
		CharacterActorComponent characterActorComponent = CaptainInfo?.ActorComp;
		if (val == null || characterActorComponent == null)
		{
			return null;
		}
		TmpCaptainQuat.FromUeQuat(characterActorComponent.ActorRotationProxy.Quaternion((Quat)null));
		TmpCaptainQuat.Multiply(val.GetRotation(), TmpCaptainQuat);
		TmpCaptainQuat.Rotator(TmpMemberTargetRotation);
		return TmpMemberTargetRotation;
	}

	private void MoveAllReadyMembersToTarget()
	{
		foreach (KeyValuePair<int, MonsterEcologyInfo> item in GroupInfo)
		{
			MonsterEcologyInfo value = item.Value;
			if (value.GroupEcologyState == EGroupEcologyState.Ready && (value.MoveComp == null || !value.MoveComp.MoveController.IsMoving()))
			{
				MoveMemberToTarget(value);
			}
		}
	}

	private void MoveMemberToTarget(MonsterEcologyInfo info)
	{
		BaseMoveComponent moveComp = info.MoveComp;
		if (moveComp == null || !((EntityComponent)moveComp).Active)
		{
			return;
		}
		Vector memberTargetLocation = GetMemberTargetLocation(info);
		if (memberTargetLocation != null)
		{
			info.TargetLocation.DeepCopy(memberTargetLocation);
			float num = Math.Max(30f, info.ActorComp.Radius);
			MoveToPointConfigImpl moveConfig = new MoveToPointConfigImpl
			{
				Position = info.TargetLocation,
				CallbackList = new List<Action<ELevelEventState>>
				{
					(ELevelEventState result) =>
					{
						OnMoveToTargetCallback(result, info);
					}
				},
				Distance = 30f + num,
				MoveState = ECharMoveState.Walk,
				ReturnTimeoutFailed = 3f
			};
			moveComp.MoveController.NavigateMoveToLocation(moveConfig, false, clear: true, "MonsterGroupEcologyInfo.MoveMemberToTarget");
		}
	}

	private void OnMoveToTargetCallback(ELevelEventState result, MonsterEcologyInfo info)
	{
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		if (info.ActorComp == null || !GroupInfo.ContainsKey(info.EntityId))
		{
			return;
		}
		Rotator memberTargetRotation = GetMemberTargetRotation(info);
		if (memberTargetRotation != null)
		{
			info.TargetRotator.DeepCopy(memberTargetRotation);
		}
		else
		{
			info.TargetRotator.DeepCopy(info.ActorComp.ActorRotationProxy);
		}
		if (result != ELevelEventState.Success)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("EntityId", info.EntityId);
			buffer[1] = ("PbDataId", info.PbDataId);
			buffer[2] = ("Result", result);
			instance.Warn((ELogModule)97, (ELogAuthor)43, "[GroupAi.Ecology] MoveMemberToTarget 移动失败，强行设置坐标进入生态", (ReadOnlySpan<(string, object)>)buffer);
			CharacterAnimationComponent component = ((EntityComponent)info.ActorComp).Entity.GetComponent<CharacterAnimationComponent>();
			Nullable val = component?.GetMeshTransform();
			info.ActorComp?.SetActorLocationAndRotation(info.TargetLocation.ToUeVector(false), info.TargetRotator.ToUeRotator(), "MoveToInitLocationCallback");
			if (val.HasValue)
			{
				component?.SetModelBuffer(val.Value, 200f);
			}
		}
		else
		{
			CharacterAnimationComponent component2 = ((EntityComponent)info.ActorComp).Entity.GetComponent<CharacterAnimationComponent>();
			Nullable val2 = component2?.GetMeshTransform();
			info.ActorComp?.SetActorRotation(info.TargetRotator.ToUeRotator(), "MoveToInitLocationCallback", sweep: false);
			if (val2.HasValue)
			{
				component2?.SetModelBuffer(val2.Value, 200f);
			}
		}
		if (MoveToLocationController.DebugDraw)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, info.TargetLocation.ToUeVector(false), 30f, 10, (Nullable)ColorUtils.LinearCyan, 5f, 0f);
		}
		info.GroupEcologyState = EGroupEcologyState.Ecology;
	}

	public bool ShouldRemove()
	{
		return GroupInfo.Count == 0;
	}

	public void Clear()
	{
		foreach (KeyValuePair<int, MonsterEcologyInfo> item in GroupInfo)
		{
			MonsterEcologyInfo value = item.Value;
			if (value.GroupEcologyState == EGroupEcologyState.Ecology)
			{
				value.GroupEcologyState = EGroupEcologyState.None;
			}
		}
		GroupInfo.Clear();
		InGroupEcologyPerform = false;
	}

	private static CharacterActorComponent? TryResolveActorComp(int pbDataId)
	{
		List<EntityHandle> outEntities = new List<EntityHandle>();
		CreatureModel.Instance.GetEntitiesWithPbDataId(pbDataId, ref outEntities);
		if (outEntities.Count == 0)
		{
			return null;
		}
		WorldEntity entity = outEntities[0].Entity;
		if (entity == null)
		{
			return null;
		}
		CharacterActorComponent component = ((Entity)entity).GetComponent<CharacterActorComponent>();
		BaseMoveComponent component2 = ((Entity)entity).GetComponent<BaseMoveComponent>();
		if (component == null || !((EntityComponent)component).Active || component2 == null || !((EntityComponent)component2).Active)
		{
			return null;
		}
		return component;
	}
}
