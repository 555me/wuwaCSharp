using System.Runtime.CompilerServices;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.MechaRangedCollect;

public sealed class MechaRangedCollectSession : SceneInteractHookSessionBase<MechaRangedCollectPoint>
{
	public MechaRangedCollectNetGateway NetGateway { get; }

	public FVectorDouble HookLocation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public bool CollectingWithProgress { get; }

	public long EffectBuffId { get; }

	public float ReturnInitialSpeed { get; }

	public bool ExecuteRequested { get; private set; }

	public bool EffectHitTarget { get; private set; }

	public bool PresentationFinished { get; private set; }

	public bool CollectAttempted { get; private set; }

	public bool CollectExecuted { get; private set; }

	public bool LogicalCollectSucceeded { get; private set; }

	public bool LogicalCollectFailed { get; private set; }

	public bool SkillEnded { get; private set; }

	public bool LogicalCollectResolved
	{
		get
		{
			if (!LogicalCollectSucceeded)
			{
				return LogicalCollectFailed;
			}
			return true;
		}
	}

	public bool CanExecuteCollect
	{
		get
		{
			if (State == ESceneInteractHookSessionState.Active && ExecuteRequested && EffectHitTarget)
			{
				return !CollectAttempted;
			}
			return false;
		}
	}

	public MechaRangedCollectSession(long token, int pointId, int skillId, long serverEntityId, MechaRangedCollectPoint point, SceneInteractCommitContext commitContext, MechaRangedCollectNetGateway netGateway, FVectorDouble hookLocation, bool collectingWithProgress, long effectBuffId, float returnInitialSpeed)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		NetGateway = netGateway;
		HookLocation = hookLocation;
		CollectingWithProgress = collectingWithProgress;
		EffectBuffId = effectBuffId;
		ReturnInitialSpeed = returnInitialSpeed;
		base._002Ector(token, pointId, skillId, serverEntityId, point, commitContext);
	}

	public EMechaRangedCollectRequestResult RequestExecute()
	{
		ESceneInteractHookSessionState state = State;
		if ((uint)(state - 3) <= 1u)
		{
			return EMechaRangedCollectRequestResult.RejectedSessionClosing;
		}
		if (CollectAttempted || ExecuteRequested)
		{
			return EMechaRangedCollectRequestResult.AlreadyExecuted;
		}
		if (State == ESceneInteractHookSessionState.Prepared)
		{
			return EMechaRangedCollectRequestResult.RejectedNoSession;
		}
		ExecuteRequested = true;
		return EMechaRangedCollectRequestResult.AcceptedPending;
	}

	public EMechaRangedCollectRequestResult MarkEffectHitTarget()
	{
		ESceneInteractHookSessionState state = State;
		if ((uint)(state - 3) <= 1u)
		{
			return EMechaRangedCollectRequestResult.RejectedSessionClosing;
		}
		if (CollectAttempted || EffectHitTarget)
		{
			return EMechaRangedCollectRequestResult.AlreadyExecuted;
		}
		EffectHitTarget = true;
		return EMechaRangedCollectRequestResult.AcceptedPending;
	}

	public void MarkPresentationFinished()
	{
		PresentationFinished = true;
	}

	public bool TryBeginCollect()
	{
		if (CollectAttempted)
		{
			return false;
		}
		CollectAttempted = true;
		return true;
	}

	public void MarkCollectExecuted()
	{
		ExecuteRequested = false;
		CollectExecuted = true;
	}

	public bool TryMarkLogicalCollectSucceeded()
	{
		if (LogicalCollectResolved)
		{
			return false;
		}
		LogicalCollectSucceeded = true;
		return true;
	}

	public bool TryMarkLogicalCollectFailed()
	{
		if (LogicalCollectResolved)
		{
			return false;
		}
		LogicalCollectFailed = true;
		return true;
	}

	public void MarkSkillEnded()
	{
		SkillEnded = true;
	}
}
