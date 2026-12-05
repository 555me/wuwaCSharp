using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Battle;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class PostProcessTrigger
{
	private UBoxComponent? InnerBox;

	private UBoxComponent? OuterBox;

	private UKuroPostProcessComponent? PostProcess;

	public double TransitionTime;

	private EPostProcessTriggerState? TargetState;

	private StateMachine<PostProcessTrigger, EPostProcessTriggerState>? StateMachine;

	private EWuYinQuState? WuYinQuBattleState;

	private string WuYinQuActorKey = "";

	public void Init(UBoxComponent innerBoxCollision, UBoxComponent outerBoxCollision, UKuroPostProcessComponent postProcess, double transitionTime, EWuYinQuState wuYinQuBattleState, string wuYinQuActorKey)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		WuYinQuActorKey = wuYinQuActorKey;
		WuYinQuBattleState = wuYinQuBattleState;
		StateMachine = new StateMachine<PostProcessTrigger, EPostProcessTriggerState>(this, (Action<EPostProcessTriggerState, EPostProcessTriggerState>)null);
		StateMachine.AddState<PostProcessTriggerStateInside>(EPostProcessTriggerState.Inside, (IEntityArgs)null);
		StateMachine.AddState<PostProcessTriggerStateOutside>(EPostProcessTriggerState.Outside, (IEntityArgs)null);
		StateMachine.AddState<PostProcessTriggerStateInsideToOutside>(EPostProcessTriggerState.InsideToOutSide, (IEntityArgs)null);
		StateMachine.AddState<PostProcessTriggerStateOutsideToInside>(EPostProcessTriggerState.OutsideToInside, (IEntityArgs)null);
		StateMachine.Start(EPostProcessTriggerState.Outside);
		InnerBox = innerBoxCollision;
		OuterBox = outerBoxCollision;
		PostProcess = postProcess;
		TransitionTime = transitionTime;
		TargetState = EPostProcessTriggerState.Outside;
		((UPostProcessComponent)PostProcess).BlendWeight = 0f;
		((UPostProcessComponent)PostProcess).bUnbound = true;
		((UPrimitiveComponent)InnerBox).OnComponentBeginOverlapNoGcAlloc.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent>)OnInnerComponentBeginOverlap);
		((UPrimitiveComponent)OuterBox).OnComponentEndOverlap.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int>)OnOuterComponentEndOverlap);
		TArray<AActor> val = new TArray<AActor>();
		((UPrimitiveComponent)InnerBox).GetOverlappingActors(ref val, default(TSubclassOf<AActor>));
		if (val == null)
		{
			return;
		}
		for (int i = 0; i < val.Num(); i++)
		{
			if (IsRelativeActor(val.Get(i)))
			{
				TargetState = EPostProcessTriggerState.Inside;
			}
		}
	}

	public string GetWuYinQuBattleKey()
	{
		return WuYinQuActorKey;
	}

	public EWuYinQuState? GetWuYinQuBattleState()
	{
		return WuYinQuBattleState;
	}

	public UKuroPostProcessComponent? GetPostProcessComponent()
	{
		return PostProcess;
	}

	private void OnInnerComponentBeginOverlap(UPrimitiveComponent? overlappedComponent, AActor? otherActor, UPrimitiveComponent? otherComp)
	{
		if (IsRelativeActor(otherActor))
		{
			TargetState = EPostProcessTriggerState.Inside;
		}
	}

	private bool IsRelativeActor(AActor? otherActor)
	{
		if (otherActor == null || !((UnrealObject)otherActor).IsValid())
		{
			return false;
		}
		AActor myRoleTrigger = RoleTriggerController.Instance.GetMyRoleTrigger();
		if (otherActor == myRoleTrigger)
		{
			return true;
		}
		return false;
	}

	private void OnOuterComponentEndOverlap(UPrimitiveComponent? overlappedComponent, AActor? otherActor, UPrimitiveComponent? otherComp, int otherBodyIndex)
	{
		if (IsRelativeActor(otherActor))
		{
			TargetState = EPostProcessTriggerState.Outside;
		}
	}

	public void Tick(float deltaTime)
	{
		if (StateMachine.CurrentState != TargetState)
		{
			if (StateMachine.CurrentState == EPostProcessTriggerState.Inside)
			{
				StateMachine.Switch(EPostProcessTriggerState.InsideToOutSide);
			}
			else if (StateMachine.CurrentState == EPostProcessTriggerState.Outside)
			{
				StateMachine.Switch(EPostProcessTriggerState.OutsideToInside);
			}
		}
		StateMachine.Update(deltaTime);
	}

	public void Dispose()
	{
		((UPrimitiveComponent)InnerBox).OnComponentBeginOverlapNoGcAlloc.Remove((Action<UPrimitiveComponent, AActor, UPrimitiveComponent>)OnInnerComponentBeginOverlap);
		((UPrimitiveComponent)OuterBox).OnComponentEndOverlap.Remove((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int>)OnOuterComponentEndOverlap);
	}
}
