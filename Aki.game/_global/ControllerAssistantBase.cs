public abstract class ControllerAssistantBase
{
	public void Init()
	{
		OnInit();
	}

	protected virtual void OnInit()
	{
	}

	public virtual void OnRegisterNetEvent()
	{
	}

	public virtual void OnUnRegisterNetEvent()
	{
	}

	public virtual void OnAddEvents()
	{
	}

	public virtual void OnRemoveEvents()
	{
	}

	public void Destroy()
	{
		OnDestroy();
	}

	protected abstract void OnDestroy();
}
