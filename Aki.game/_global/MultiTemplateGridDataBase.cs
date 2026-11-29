public abstract class MultiTemplateGridDataBase<TData, TProxy> : IMultiTemplateGridData<TData, TProxy>, IMultiTemplateGridData where TProxy : ISyncGridProxy<TData>
{
	public TData Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public abstract int GetTemplateIndex();

	public abstract TProxy CreateProxy();

	public virtual bool IsNavigable()
	{
		return true;
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
