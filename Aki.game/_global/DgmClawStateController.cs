using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.DollGrabMachine;
using CSharpScript.Game.LevelGamePlay.DollGrabMachine.DollGrabMachineClawState;
using UnrealEngine;

public class DgmClawStateController
{
	private SceneItemDollGrabMachineComponent? Owner;

	private DgmClawBaseMoveState? CurrentStateInternal;

	private EDollGrabMachineClawState? LastStateInternal;

	private readonly List<EDollGrabMachineClawState> TargetStateList = new List<EDollGrabMachineClawState>();

	private DgmClawIdleState? IdleState;

	private DgmClawMovingDownState? MovingDownState;

	private DgmClawMovingUpState? MovingUpState;

	private DgmClawGrabState? GrabState;

	private DgmClawReleaseState? ReleaseState;

	private DgmClawResetState? ResetState;

	private AActor? ClawActorInternal;

	private Dictionary<FName, AActor> ClawPartMap = new Dictionary<FName, AActor>();

	private readonly List<AActor> ClawPartActorList = new List<AActor>();

	private AKuroLevelSequenceActor? ClawAnimSeqActorInternal;

	public AKuroLevelSequenceActor? ClawAnimSeqActor => ClawAnimSeqActorInternal;

	public EDollGrabMachineClawState? LastState => LastStateInternal;

	public DgmClawBaseMoveState? CurrentState => CurrentStateInternal;

	public DgmClawStateController(SceneItemDollGrabMachineComponent owner, AActor clawActor, AActor clawRootCtrlActor, AActor clawChainActor, FTransformDouble clawTransform)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		Owner = owner;
		ClawActorInternal = clawActor;
		IdleState = new DgmClawIdleState(Owner, clawActor, clawRootCtrlActor, clawTransform);
		MovingDownState = new DgmClawMovingDownState(Owner, clawActor, clawRootCtrlActor, clawChainActor, clawTransform);
		MovingUpState = new DgmClawMovingUpState(Owner, clawActor, clawRootCtrlActor, clawChainActor, clawTransform);
		GrabState = new DgmClawGrabState(Owner, clawActor, clawRootCtrlActor, clawTransform);
		ReleaseState = new DgmClawReleaseState(Owner, clawActor, clawRootCtrlActor, clawTransform);
		ResetState = new DgmClawResetState(Owner, clawActor, clawRootCtrlActor, clawTransform);
		EventSystem.Instance.AddWithTarget(((EntityComponent)Owner).Entity, EEventName.OnDollGrabMachineClawStateEnd, OnStateExit);
	}

	public void Init()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<FName> enumerator = ClawActorInternal.Tags.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				FName current = enumerator.Current;
				if (((object)current/*cast due to constrained. prefix*/).ToString().StartsWith("Claw_"))
				{
					ClawPartMap.Add(current, ClawActorInternal);
					ClawPartActorList.Add(ClawActorInternal);
					break;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		CollectClawPart(ClawActorInternal);
		AKuroLevelSequenceActor val = ActorSystem.Instance.Get<AKuroLevelSequenceActor>(AKuroLevelSequenceActor.StaticClass(), Owner.ActorTransform, (AActor)null, false);
		if (val == null)
		{
			return;
		}
		((ALevelSequenceActor)val).SetSequence(DollGrabModel.Instance.DollGrabClawSequence);
		foreach (FName key in ClawPartMap.Keys)
		{
			TArray<AActor> val2 = new TArray<AActor>();
			val2.Add(ClawPartMap[key]);
			TArray<AActor> val3 = val2;
			((ALevelSequenceActor)val).SetBindingByTag(key, ref val3, false, false);
		}
		ClawAnimSeqActorInternal = val;
	}

	public void Dispose()
	{
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)Owner).Entity, EEventName.OnDollGrabMachineClawStateEnd, OnStateExit);
		if (ClawAnimSeqActorInternal != null && ((UnrealObject)ClawAnimSeqActorInternal).IsValid())
		{
			ActorSystem.Instance.Put("DgmClawStateController.Dispose", (AActor)(object)ClawAnimSeqActorInternal, (TClearFunction)null);
		}
		ClawAnimSeqActorInternal = null;
		ClawPartMap.Clear();
		ClawPartActorList.Clear();
	}

	public void SetTargetState(EDollGrabMachineClawState targetState)
	{
		if (targetState == CurrentStateInternal?.ClawState)
		{
			return;
		}
		TargetStateList.Add(targetState);
		if (TargetStateList.Count != 1)
		{
			DgmClawBaseMoveState? currentStateInternal = CurrentStateInternal;
			if (currentStateInternal == null || currentStateInternal.ClawState != EDollGrabMachineClawState.Idle)
			{
				return;
			}
		}
		ChangeState();
	}

	public void ChangeState()
	{
		if (TargetStateList.Count == 0)
		{
			return;
		}
		EDollGrabMachineClawState? eDollGrabMachineClawState = null;
		eDollGrabMachineClawState = ((CurrentStateInternal != null) ? CurrentStateInternal?.TargetState : new EDollGrabMachineClawState?(TargetStateList[0]));
		if (eDollGrabMachineClawState.HasValue)
		{
			if (CurrentStateInternal != null)
			{
				CurrentStateInternal.Exit();
				LastStateInternal = CurrentStateInternal.ClawState;
			}
			switch (eDollGrabMachineClawState)
			{
			case EDollGrabMachineClawState.Idle:
				CurrentStateInternal = IdleState;
				break;
			case EDollGrabMachineClawState.MovingDown:
				CurrentStateInternal = MovingDownState;
				break;
			case EDollGrabMachineClawState.MovingUp:
				CurrentStateInternal = MovingUpState;
				break;
			case EDollGrabMachineClawState.Grabbing:
				CurrentStateInternal = GrabState;
				break;
			case EDollGrabMachineClawState.Release:
				CurrentStateInternal = ReleaseState;
				break;
			case EDollGrabMachineClawState.Reset:
				CurrentStateInternal = ResetState;
				break;
			default:
				Log.Instance.Warn((ELogModule)338, (ELogAuthor)94, "[DgmClawStateController] 无效的钩爪状态", new ReadOnlySpan<(string, object)>(("nextState", (object)eDollGrabMachineClawState)));
				return;
			}
			if (CurrentStateInternal != null)
			{
				CurrentStateInternal.Enter();
				EventSystem.Instance.Emit(EEventName.OnDollGrabMachineClawStateStart, CurrentStateInternal.ClawState);
			}
			if (CurrentStateInternal?.ClawState == TargetStateList[0])
			{
				ListExtensions.Shift<EDollGrabMachineClawState>((IList<EDollGrabMachineClawState>)TargetStateList);
			}
		}
	}

	private void OnStateExit()
	{
		ChangeState();
	}

	private void CollectClawPart(AActor actor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		TArray<AActor> val = new TArray<AActor>();
		actor.GetAttachedActors(ref val, true);
		Enumerator<AActor> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				AActor current = enumerator.Current;
				Enumerator<FName> enumerator2 = current.Tags.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						FName current2 = enumerator2.Current;
						if (((object)current2/*cast due to constrained. prefix*/).ToString().StartsWith("Claw_"))
						{
							ClawPartMap.Add(current2, current);
							ClawPartActorList.Add(current);
							break;
						}
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
				}
				CollectClawPart(current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public bool CheckActorInClawPart(AActor actor)
	{
		return ClawPartActorList.Contains(actor);
	}
}
