public class LevelBuffBase
{
	protected readonly Entity Entity;

	protected readonly long BuffId;

	protected readonly string[] Params;

	protected readonly float Param1;

	protected readonly float Param2;

	public LevelBuffBase(Entity entity, long buffId, string[] @params, float param1, float param2)
	{
		Entity = entity;
		BuffId = buffId;
		Params = @params;
		Param1 = param1;
		Param2 = param2;
	}

	public virtual void OnCreated()
	{
	}

	public virtual void OnRemoved(bool bPremature)
	{
	}

	public virtual void OnStackChanged(int newCount, int oldCount, bool bPremature)
	{
	}
}
