public class FloroRanchEntityComponentBase
{
	[StaticVariableRuleIgnore]
	public static int Id;

	protected bool NeedTick;

	protected FloroRanchEntityBase? OwnerEntity;

	public void Create(FloroRanchEntityBase ownerEntity)
	{
		OwnerEntity = ownerEntity;
		OnCreate();
	}

	public void Init()
	{
		OnInit();
	}

	public void Tick(float deltaTime)
	{
		if (NeedTick)
		{
			OnTick(deltaTime);
		}
	}

	public void End()
	{
		OnEnd();
	}

	protected virtual void OnCreate()
	{
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnTick(float deltaTime)
	{
	}

	protected virtual void OnEnd()
	{
	}
}
