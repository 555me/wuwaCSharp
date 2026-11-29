using CSharpScript.Game.Common.Event;

public class UiMechaStateMachineComponent : UiModelComponentBase
{
	private UiModelDataComponent? ModelDataComponent;

	private EMechaStateType MechaState;

	private bool IsForceState;

	private bool ForceEnterLoop;

	private bool ForceBlend;

	protected override void OnInit()
	{
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnMechaMeshLoadComplete);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnMechaMeshLoadComplete);
	}

	public void SetState(EMechaStateType mechaState)
	{
		MechaState = mechaState;
		IsForceState = false;
		ForceEnterLoop = false;
		ForceBlend = false;
		Execute();
	}

	public void ForceSetState(EMechaStateType mechaState, bool forceEnterLoop, bool forceBlend)
	{
		MechaState = mechaState;
		IsForceState = true;
		ForceEnterLoop = forceEnterLoop;
		ForceBlend = forceBlend;
		Execute();
	}

	public bool IsPartState(EMechaStateType mechaState)
	{
		return false;
	}

	public bool IsStateLooping(EMechaStateType mechaState)
	{
		return false;
	}

	public bool IsDiyLooping()
	{
		return false;
	}

	public void OnMechaMeshLoadComplete()
	{
		Execute();
	}

	private void Execute()
	{
		ModelDataComponent.GetModelLoadState();
		_ = 2;
	}
}
