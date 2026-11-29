using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.NPC.Tuanzi;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class UiDangoStateMachineComponent : UiModelComponentBase
{
	private EDangoState DangoState;

	private float DangoStateParam;

	private float DangoStateParam2;

	private UiModelDataComponent? ModelDataComponent;

	private UiModelActorComponent? ActorComponent;

	protected override void OnInit()
	{
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnDangoMeshLoadComplete);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnDangoMeshLoadComplete);
	}

	public void SetState(EDangoState dangoState, float stateParam = 0f, float stateParam2 = 0f)
	{
		DangoState = dangoState;
		DangoStateParam = stateParam;
		DangoStateParam2 = stateParam2;
		Execute();
	}

	private void Execute()
	{
		if (ModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete)
		{
			ABP_TuanziNPC_C dangoBp = GetDangoBp();
			switch (DangoState)
			{
			case EDangoState.ActionPerform:
				dangoBp?.StartActionPerform((EDangoActionPerformType)DangoStateParam);
				break;
			case EDangoState.MoveJump:
				dangoBp?.StartJumpWithParams(DangoStateParam, DangoStateParam2);
				break;
			}
		}
	}

	public ABP_TuanziNPC_C? GetDangoBp()
	{
		USkeletalMeshComponent val = ActorComponent?.MainMeshComponent;
		if (val == null)
		{
			return null;
		}
		return ActorComponent?.GetDangoAnimInstanceFromSkeletalMesh(val);
	}

	public void OnDangoMeshLoadComplete()
	{
		Execute();
	}
}
