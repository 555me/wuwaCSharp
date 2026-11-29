using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TEntityBatchRefreshUnion
{
	public TEntityBatchRefresh Type { get; set; }

	public object Value { get; set; }

	public TEntityBatchRefreshUnion()
	{
		Type = TEntityBatchRefresh.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRandomBatchPoolRefreshT AsIRandomBatchPoolRefresh()
	{
		return As<IRandomBatchPoolRefreshT>();
	}

	public static TEntityBatchRefreshUnion FromIRandomBatchPoolRefresh(IRandomBatchPoolRefreshT _irandombatchpoolrefresh)
	{
		return new TEntityBatchRefreshUnion
		{
			Type = TEntityBatchRefresh.IRandomBatchPoolRefresh,
			Value = _irandombatchpoolrefresh
		};
	}

	public IRandomBatchRefreshT AsIRandomBatchRefresh()
	{
		return As<IRandomBatchRefreshT>();
	}

	public static TEntityBatchRefreshUnion FromIRandomBatchRefresh(IRandomBatchRefreshT _irandombatchrefresh)
	{
		return new TEntityBatchRefreshUnion
		{
			Type = TEntityBatchRefresh.IRandomBatchRefresh,
			Value = _irandombatchrefresh
		};
	}

	public ISequenceBatchRefreshT AsISequenceBatchRefresh()
	{
		return As<ISequenceBatchRefreshT>();
	}

	public static TEntityBatchRefreshUnion FromISequenceBatchRefresh(ISequenceBatchRefreshT _isequencebatchrefresh)
	{
		return new TEntityBatchRefreshUnion
		{
			Type = TEntityBatchRefresh.ISequenceBatchRefresh,
			Value = _isequencebatchrefresh
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEntityBatchRefreshUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEntityBatchRefresh.IRandomBatchPoolRefresh => IRandomBatchPoolRefresh.Pack(builder, _o.AsIRandomBatchPoolRefresh()).Value, 
			TEntityBatchRefresh.IRandomBatchRefresh => IRandomBatchRefresh.Pack(builder, _o.AsIRandomBatchRefresh()).Value, 
			TEntityBatchRefresh.ISequenceBatchRefresh => ISequenceBatchRefresh.Pack(builder, _o.AsISequenceBatchRefresh()).Value, 
			_ => 0, 
		};
	}
}
