namespace CSharpScript.Game.Ui;

public abstract class UiControllerBase : ControllerBase
{
	public override bool Init()
	{
		bool result = ((ControllerBase)this).Init();
		OnRegisterNetEvent();
		OnAddEvents();
		OnAddOpenViewCheckFunction();
		return result;
	}

	public override bool Clear()
	{
		OnUnRegisterNetEvent();
		OnRemoveEvents();
		OnRemoveOpenViewCheckFunction();
		return ((ControllerBase)this).Clear();
	}

	protected virtual void OnRegisterNetEvent()
	{
	}

	protected virtual void OnUnRegisterNetEvent()
	{
	}

	protected virtual void OnAddEvents()
	{
	}

	protected virtual void OnRemoveEvents()
	{
	}

	protected virtual void OnAddOpenViewCheckFunction()
	{
	}

	protected virtual void OnRemoveOpenViewCheckFunction()
	{
	}
}
