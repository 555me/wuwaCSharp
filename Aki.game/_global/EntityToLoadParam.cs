public class EntityToLoadParam : IEntityToLoadParam
{
	public long MaxLoadingCount { get; set; } = 4L;

	public long LoadingInterval { get; set; }

	public string MaxLoadingDebugName { get; set; } = "MAX_LOADING_ENTITY_COUNT";

	public string LoadingIntervalDebugName { get; set; } = "LOADING_INTERVAL";

	public EntityToLoadParam()
	{
	}

	public EntityToLoadParam(IEntityToLoadParam? entityToLoadParam = null, long? maxLoadingCount = null, long? loadingInterval = null, string? maxLoadingDebugName = null, string? loadingIntervalDebugName = null)
	{
		if (entityToLoadParam != null)
		{
			MaxLoadingCount = entityToLoadParam.MaxLoadingCount;
			LoadingInterval = entityToLoadParam.LoadingInterval;
			MaxLoadingDebugName = entityToLoadParam.MaxLoadingDebugName;
			LoadingIntervalDebugName = entityToLoadParam.LoadingIntervalDebugName;
		}
		else
		{
			MaxLoadingCount = maxLoadingCount ?? MaxLoadingCount;
			LoadingInterval = loadingInterval ?? LoadingInterval;
			MaxLoadingDebugName = maxLoadingDebugName ?? MaxLoadingDebugName;
			LoadingIntervalDebugName = loadingIntervalDebugName ?? LoadingIntervalDebugName;
		}
	}

	public void Reset()
	{
		MaxLoadingCount = 4L;
		LoadingInterval = 0L;
	}
}
