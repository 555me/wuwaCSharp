namespace CSharpScript.Game.Module.TrapDefense;

public abstract class TrapMapComponentBase
{
	[StaticVariableRuleIgnore]
	private static int IncId;

	private bool EnableInner;

	private bool FirstEnable;

	private bool EnableTickInner;

	private int ComponentIdInternal;

	public TrapMapEntity Parent { get; }

	public int ComponentId
	{
		get
		{
			if (ComponentIdInternal == 0)
			{
				ComponentIdInternal = GenComponentId();
			}
			return ComponentIdInternal;
		}
		set
		{
			ComponentIdInternal = value;
		}
	}

	public bool Enable
	{
		get
		{
			return EnableInner;
		}
		set
		{
			EnableInner = value;
			if (value)
			{
				if (FirstEnable)
				{
					FirstEnable = false;
					OnStart();
				}
				OnEnable();
			}
			else
			{
				OnDisable();
			}
		}
	}

	public bool EnableTick
	{
		get
		{
			return EnableTickInner;
		}
		set
		{
			EnableTickInner = value;
		}
	}

	public abstract ETrapDefenseMapComponent ComponentType { get; }

	public TrapMapComponentBase(TrapMapEntity parent)
	{
		Parent = parent;
	}

	public static int GenComponentId()
	{
		IncId++;
		return IncId;
	}

	public void Init()
	{
		FirstEnable = true;
		OnInit();
	}

	public void Add()
	{
		OnAdd();
	}

	public void Remove()
	{
		OnRemove();
	}

	public void Tick(float delta)
	{
		if (Enable && EnableTick)
		{
			OnTick(delta);
		}
	}

	protected virtual void OnAdd()
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnEnable()
	{
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected virtual void OnDisable()
	{
	}

	protected virtual void OnRemove()
	{
	}

	protected virtual void OnInit()
	{
	}
}
