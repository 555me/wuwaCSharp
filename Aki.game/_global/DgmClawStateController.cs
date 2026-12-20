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

	private int InitializationVersion;

	private int OwnerInitializationVersion = -1;

	private bool IsInitializingInternal;

	private bool IsInitializedInternal;

	private bool IsDisposedInternal;

	public bool IsInitialized => IsInitializedInternal;

	public AKuroLevelSequenceActor? ClawAnimSeqActor => ClawAnimSeqActorInternal;

	public EDollGrabMachineClawState? LastState => LastStateInternal;

	public DgmClawBaseMoveState? CurrentState => CurrentStateInternal;

	public DgmClawStateController(SceneItemDollGrabMachineComponent owner, AActor clawActor, AActor clawRootCtrlActor, AActor clawChainActor, FTransformDouble clawTransform)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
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

	public bool Init()
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		SceneItemDollGrabMachineComponent owner = Owner;
		int ownerInitializationVersion = owner?.ActorInitializationVersion ?? (-1);
		AActor clawActorInternal = ClawActorInternal;
		ULevelSequence dollGrabClawSequence = DollGrabModel.Instance.DollGrabClawSequence;
		if (!IsDisposedInternal && !IsInitializingInternal && owner != null && ((EntityComponent)owner).Valid && clawActorInternal != null && ((UnrealObject)clawActorInternal).IsValid() && dollGrabClawSequence != null && ((UnrealObject)dollGrabClawSequence).IsValid())
		{
			SceneItemActorComponent component = ((EntityComponent)owner).Entity.GetComponent<SceneItemActorComponent>();
			if (component != null && component.GetIsSceneInteractionLoadCompleted())
			{
				if (IsInitializedInternal)
				{
					AKuroLevelSequenceActor? clawAnimSeqActorInternal = ClawAnimSeqActorInternal;
					if (clawAnimSeqActorInternal != null && ((UnrealObject)clawAnimSeqActorInternal).IsValid())
					{
						return true;
					}
				}
				IsInitializedInternal = false;
				ClawAnimSeqActorInternal = null;
				ClawPartMap.Clear();
				ClawPartActorList.Clear();
				IsInitializingInternal = true;
				OwnerInitializationVersion = ownerInitializationVersion;
				int num = ++InitializationVersion;
				Dictionary<FName, AActor> dictionary = new Dictionary<FName, AActor>();
				List<AActor> list = new List<AActor>();
				HashSet<AActor> hashSet = new HashSet<AActor>();
				AKuroLevelSequenceActor val = null;
				bool flag = false;
				try
				{
					if (!CollectClawPart(clawActorInternal, num, dollGrabClawSequence, dictionary, list, hashSet))
					{
						return false;
					}
					FTransformDouble actorTransform = owner.ActorTransform;
					if (!IsInitializationCurrent(num, dollGrabClawSequence))
					{
						return false;
					}
					val = ActorSystem.Instance.Get<AKuroLevelSequenceActor>(AKuroLevelSequenceActor.StaticClass(), actorTransform, (AActor)null, false);
					if (!IsInitializationCurrent(num, dollGrabClawSequence) || val == null || !((UnrealObject)val).IsValid())
					{
						return false;
					}
					ClawAnimSeqActorInternal = val;
					((ALevelSequenceActor)val).SetSequence(dollGrabClawSequence);
					if (!IsInitializationCurrent(num, dollGrabClawSequence) || !((UnrealObject)val).IsValid())
					{
						return false;
					}
					foreach (KeyValuePair<FName, AActor> item in dictionary)
					{
						if (!IsInitializationCurrent(num, dollGrabClawSequence) || !((UnrealObject)val).IsValid() || !((UnrealObject)item.Value).IsValid())
						{
							return false;
						}
						AKuroLevelSequenceActor val2 = val;
						FName key = item.Key;
						TArray<AActor> val3 = new TArray<AActor>();
						val3.Add(item.Value);
						TArray<AActor> val4 = val3;
						((ALevelSequenceActor)val2).SetBindingByTag(key, ref val4, false, false);
						if (!IsInitializationCurrent(num, dollGrabClawSequence) || !((UnrealObject)val).IsValid())
						{
							return false;
						}
					}
					foreach (KeyValuePair<FName, AActor> item2 in dictionary)
					{
						ClawPartMap.Add(item2.Key, item2.Value);
					}
					foreach (AActor item3 in list)
					{
						ClawPartActorList.Add(item3);
					}
					IsInitializedInternal = true;
					flag = true;
					return true;
				}
				finally
				{
					if (num == InitializationVersion)
					{
						IsInitializingInternal = false;
						if (!flag)
						{
							IsInitializedInternal = false;
							ClawPartMap.Clear();
							ClawPartActorList.Clear();
							if (ClawAnimSeqActorInternal == val)
							{
								ClawAnimSeqActorInternal = null;
							}
						}
					}
					if (!flag)
					{
						dictionary.Clear();
						list.Clear();
						hashSet.Clear();
						if (val != null && ((UnrealObject)val).IsValid())
						{
							ActorSystem.Instance.Put("DgmClawStateController.InitFailed", (AActor)(object)val, (TClearFunction)null);
						}
					}
				}
			}
		}
		return false;
	}

	private bool IsInitializationCurrent(int initializationVersion, ULevelSequence sequence)
	{
		if (!IsDisposedInternal && IsInitializingInternal && initializationVersion == InitializationVersion)
		{
			SceneItemDollGrabMachineComponent? owner = Owner;
			if (owner != null && ((EntityComponent)owner).Valid && Owner.ActorInitializationVersion == OwnerInitializationVersion)
			{
				AActor? clawActorInternal = ClawActorInternal;
				if (clawActorInternal != null && ((UnrealObject)clawActorInternal).IsValid() && ((UnrealObject)sequence).IsValid())
				{
					return ((EntityComponent)Owner).Entity.GetComponent<SceneItemActorComponent>()?.GetIsSceneInteractionLoadCompleted() ?? false;
				}
			}
		}
		return false;
	}

	public void Dispose()
	{
		bool isInitializingInternal = IsInitializingInternal;
		AKuroLevelSequenceActor clawAnimSeqActorInternal = ClawAnimSeqActorInternal;
		InitializationVersion++;
		OwnerInitializationVersion = -1;
		IsDisposedInternal = true;
		IsInitializingInternal = false;
		IsInitializedInternal = false;
		ClawAnimSeqActorInternal = null;
		ClawPartMap.Clear();
		ClawPartActorList.Clear();
		TargetStateList.Clear();
		CurrentStateInternal = null;
		LastStateInternal = null;
		if (Owner != null && EventSystem.Instance.HasWithTarget(((EntityComponent)Owner).Entity, EEventName.OnDollGrabMachineClawStateEnd, OnStateExit))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)Owner).Entity, EEventName.OnDollGrabMachineClawStateEnd, OnStateExit);
		}
		if (!isInitializingInternal && clawAnimSeqActorInternal != null && ((UnrealObject)clawAnimSeqActorInternal).IsValid())
		{
			ActorSystem.Instance.Put("DgmClawStateController.Dispose", (AActor)(object)clawAnimSeqActorInternal, (TClearFunction)null);
		}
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
				Log.Instance.Warn((ELogModule)341, (ELogAuthor)94, "[DgmClawStateController] 无效的钩爪状态", new ReadOnlySpan<(string, object)>(("nextState", (object)eDollGrabMachineClawState)));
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

	private bool CollectClawPart(AActor actor, int initializationVersion, ULevelSequence sequence, Dictionary<FName, AActor> collectedParts, List<AActor> collectedActors, HashSet<AActor> visitedActors)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitializationCurrent(initializationVersion, sequence) || !((UnrealObject)actor).IsValid())
		{
			return false;
		}
		if (!visitedActors.Add(actor))
		{
			return true;
		}
		Enumerator<FName> enumerator = actor.Tags.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				FName current = enumerator.Current;
				if (((object)current/*cast due to constrained. prefix*/).ToString().StartsWith("Claw_"))
				{
					if (collectedParts.TryGetValue(current, out AActor value))
					{
						if (value != actor)
						{
							Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DgmClawStateController] 钩爪部件绑定Tag重复", new ReadOnlySpan<(string, object)>(("Tag", (object)((object)current/*cast due to constrained. prefix*/).ToString())));
							return false;
						}
						break;
					}
					collectedParts.Add(current, actor);
					collectedActors.Add(actor);
					break;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		if (!IsInitializationCurrent(initializationVersion, sequence) || !((UnrealObject)actor).IsValid())
		{
			return false;
		}
		TArray<AActor> val = new TArray<AActor>();
		actor.GetAttachedActors(ref val, true);
		if (!IsInitializationCurrent(initializationVersion, sequence) || !((UnrealObject)actor).IsValid())
		{
			return false;
		}
		Enumerator<AActor> enumerator2 = val.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				AActor current2 = enumerator2.Current;
				if (!CollectClawPart(current2, initializationVersion, sequence, collectedParts, collectedActors, visitedActors))
				{
					return false;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
		return true;
	}

	public bool CheckActorInClawPart(AActor actor)
	{
		return ClawPartActorList.Contains(actor);
	}
}
