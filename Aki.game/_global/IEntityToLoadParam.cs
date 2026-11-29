public interface IEntityToLoadParam
{
	long MaxLoadingCount { get; set; }

	long LoadingInterval { get; set; }

	string MaxLoadingDebugName { get; }

	string LoadingIntervalDebugName { get; }
}
