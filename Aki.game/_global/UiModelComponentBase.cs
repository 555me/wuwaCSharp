public abstract class UiModelComponentBase
{
	public bool NeedTick;

	private UiModelBase OwnerInternal;

	public UiModelBase Owner => OwnerInternal;

	public void Create(UiModelBase owner)
	{
		OwnerInternal = owner;
		OnCreate();
	}

	public void Init()
	{
		OnInit();
	}

	public void Start()
	{
		OnStart();
	}

	public virtual void Tick(float deltaTime)
	{
		OnTick(deltaTime);
	}

	public void End()
	{
		OnEnd();
	}

	public void Clear()
	{
		OnClear();
	}

	protected virtual void OnCreate()
	{
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnTick(float deltaTime)
	{
	}

	protected virtual void OnEnd()
	{
	}

	protected virtual void OnClear()
	{
	}
}
