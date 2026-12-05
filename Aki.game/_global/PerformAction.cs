public abstract class PerformAction
{
	public EPerformActionType Type;

	public Entity? Entity;

	public virtual void Register(Entity entity)
	{
		Entity = entity;
	}

	public virtual void UnRegister()
	{
		Entity = null;
	}

	public virtual void Begin()
	{
	}

	public virtual void Tick(double delta)
	{
	}

	public virtual void End()
	{
	}
}
