public interface IMultiTemplateGridData<TData, TProxy> : IMultiTemplateGridData where TProxy : ISyncGridProxy<TData>
{
	new TData Data { get; set; }

	new int GetTemplateIndex();
}
public interface IMultiTemplateGridData
{
	object Data { get; }

	int GetTemplateIndex();

	ISyncGridProxy CreateProxy();

	bool IsNavigable()
	{
		return true;
	}
}
