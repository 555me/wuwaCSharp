public class GameCapability : IGameCapability
{
	public virtual bool ShouldActivate()
	{
		return false;
	}

	public virtual void Activate()
	{
	}

	public virtual void OnActivated()
	{
	}

	public virtual bool ShouldDeactivate()
	{
		return false;
	}

	public virtual void Deactivate()
	{
	}

	public virtual bool? ShouldTickActive()
	{
		return false;
	}

	public virtual void OnDeactivated()
	{
	}

	public virtual void TickActive(float deltaTime)
	{
	}
}
