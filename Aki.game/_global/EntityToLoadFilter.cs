using CSharpScript.Game.Common.Event;

public class EntityToLoadFilter : Filter<EntityHandle>, IEntityToLoadParam
{
	public const long MAX_LOADING_ENTITY_COUNT = 4L;

	public const long LOADING_INTERVAL = 0L;

	private long MaxLoadingCountInternal = 4L;

	private long LoadingIntervalInternal;

	public override string DebugName => "EntityToLoadFilter";

	public string MaxLoadingDebugName => DebugName;

	public string LoadingIntervalDebugName => DebugName;

	public long MaxLoadingCount
	{
		get
		{
			return MaxLoadingCountInternal;
		}
		set
		{
			if (MaxLoadingCountInternal != value)
			{
				MaxLoadingCountInternal = value;
				EventSystem.Instance.Emit(EEventName.EntityToLoadParamUpdated, (IEntityToLoadParam)this);
			}
		}
	}

	public long LoadingInterval
	{
		get
		{
			return LoadingIntervalInternal;
		}
		set
		{
			if (LoadingIntervalInternal != value)
			{
				LoadingIntervalInternal = value;
				EventSystem.Instance.Emit(EEventName.EntityToLoadParamUpdated, (IEntityToLoadParam)this);
			}
		}
	}

	protected override bool OnInit()
	{
		EventSystem.Instance.Emit(EEventName.EntityToLoadFilterCreated, this);
		return true;
	}

	protected override bool OnCleanup()
	{
		EventSystem.Instance.Emit(EEventName.EntityToLoadFilterDestroyed, this);
		return true;
	}

	public static EntityToLoadFilter Create()
	{
		EntityToLoadFilter entityToLoadFilter = new EntityToLoadFilter();
		entityToLoadFilter.Init();
		return entityToLoadFilter;
	}
}
