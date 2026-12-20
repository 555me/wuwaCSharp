using System;
using Aki.Protocol;
using CSharpScript.Core.Extension;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.LevelGamePlay.Jellyfish.FollowShooter;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Processor;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Jellyfish;

public class JellyfishSenseDistanceBackAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : LevelEntityAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private enum EDistanceBackState
	{
		Idle,
		RequestingLeave,
		LeaveRequested
	}

	private readonly Vector LocationCache = Vector.Create();

	private EDistanceBackState State;

	private int FlowTargetEntityId;

	public override bool NeedTickInternal => true;

	public override bool ShouldActivate(Entity entity)
	{
		return ActivateCondition(entity);
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return !ActivateCondition(entity);
	}

	public override void OnActivated(Entity entity)
	{
	}

	public override void OnDeactivated(Entity entity)
	{
	}

	public override void OnDestroy(Entity entity)
	{
		ResetFlowState();
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		CalculateDistance(entity);
	}

	private bool ActivateCondition(Entity entity)
	{
		if (!RefreshFlowState(entity))
		{
			return State != EDistanceBackState.LeaveRequested;
		}
		return false;
	}

	private bool RefreshFlowState(Entity entity)
	{
		if (JellyfishFollowShooterController.Instance.CheckIsInFollow(entity))
		{
			ResetFlowState();
			return true;
		}
		int valueOrDefault = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)entity).Id, "TargetEntityId").GetValueOrDefault();
		if (valueOrDefault == FlowTargetEntityId)
		{
			return false;
		}
		FlowTargetEntityId = valueOrDefault;
		State = EDistanceBackState.Idle;
		return false;
	}

	private void CalculateDistance(Entity followEntity)
	{
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		if (State != EDistanceBackState.Idle)
		{
			return;
		}
		Vector val = followEntity.GetComponent<BaseActorComponent>()?.ActorLocationProxy;
		if (val == null)
		{
			return;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
		if (worldEntity == null)
		{
			return;
		}
		Vector val2 = ((Entity)worldEntity).GetComponent<BaseActorComponent>()?.ActorLocationProxy;
		if (val2 == null || !(followEntity.GetComponent<FollowShooterComponent>()?.GetFollowProcessor() is JellyfishFollowShooterProcessor jellyfishFollowShooterProcessor))
		{
			return;
		}
		float resetRange = jellyfishFollowShooterProcessor.GetResetRange();
		if (resetRange <= 0f)
		{
			return;
		}
		val.Subtraction(val2, LocationCache);
		if (LocationCache.SizeSquared() < (double)(resetRange * resetRange))
		{
			return;
		}
		int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)followEntity).Id, "TargetEntityId");
		if (!entityIdByEntity.HasValue || entityIdByEntity.GetValueOrDefault() <= 0)
		{
			return;
		}
		FlowTargetEntityId = entityIdByEntity.Value;
		bool valueOrDefault = BlackboardController.Instance.GetBooleanValueByEntity(((ObjectBase)followEntity).Id, "IsInInteract") == true;
		long creatureDataId = CreatureModel.Instance.GetCreatureDataId(entityIdByEntity.Value);
		if (!valueOrDefault || creatureDataId <= 0)
		{
			State = EDistanceBackState.LeaveRequested;
			JellyfishFollowShooterController.Instance.StartBackToPlayer(followEntity);
			return;
		}
		State = EDistanceBackState.RequestingLeave;
		int requestTargetEntityId = entityIdByEntity.Value;
		UniTaskExtension.Then<bool>(JellyfishFollowShooterController.Instance.RequestInteractPointEvent(creatureDataId, (FollowShooterInteractPointEventType)1), (Action<bool>)((bool isSuccess) =>
		{
			if (State == EDistanceBackState.RequestingLeave && FlowTargetEntityId == requestTargetEntityId)
			{
				JellyfishFollowShooterController.Instance.StartBackToPlayer(followEntity);
				State = (isSuccess ? EDistanceBackState.LeaveRequested : EDistanceBackState.Idle);
			}
		}));
	}

	private void ResetFlowState()
	{
		State = EDistanceBackState.Idle;
		FlowTargetEntityId = 0;
	}
}
