using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityBatchRefreshMode_UnionUnion
{
	public IEntityBatchRefreshMode_Union Type { get; set; }

	public object Value { get; set; }

	public IEntityBatchRefreshMode_UnionUnion()
	{
		Type = IEntityBatchRefreshMode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEntityBatchRefreshModeT AsIEntityBatchRefreshMode()
	{
		return As<IEntityBatchRefreshModeT>();
	}

	public static IEntityBatchRefreshMode_UnionUnion FromIEntityBatchRefreshMode(IEntityBatchRefreshModeT _ientitybatchrefreshmode)
	{
		return new IEntityBatchRefreshMode_UnionUnion
		{
			Type = IEntityBatchRefreshMode_Union.IEntityBatchRefreshMode,
			Value = _ientitybatchrefreshmode
		};
	}

	public ISequenceBatchRefreshT AsISequenceBatchRefresh()
	{
		return As<ISequenceBatchRefreshT>();
	}

	public static IEntityBatchRefreshMode_UnionUnion FromISequenceBatchRefresh(ISequenceBatchRefreshT _isequencebatchrefresh)
	{
		return new IEntityBatchRefreshMode_UnionUnion
		{
			Type = IEntityBatchRefreshMode_Union.ISequenceBatchRefresh,
			Value = _isequencebatchrefresh
		};
	}

	public IRandomBatchRefreshT AsIRandomBatchRefresh()
	{
		return As<IRandomBatchRefreshT>();
	}

	public static IEntityBatchRefreshMode_UnionUnion FromIRandomBatchRefresh(IRandomBatchRefreshT _irandombatchrefresh)
	{
		return new IEntityBatchRefreshMode_UnionUnion
		{
			Type = IEntityBatchRefreshMode_Union.IRandomBatchRefresh,
			Value = _irandombatchrefresh
		};
	}

	public IRandomBatchPoolRefreshT AsIRandomBatchPoolRefresh()
	{
		return As<IRandomBatchPoolRefreshT>();
	}

	public static IEntityBatchRefreshMode_UnionUnion FromIRandomBatchPoolRefresh(IRandomBatchPoolRefreshT _irandombatchpoolrefresh)
	{
		return new IEntityBatchRefreshMode_UnionUnion
		{
			Type = IEntityBatchRefreshMode_Union.IRandomBatchPoolRefresh,
			Value = _irandombatchpoolrefresh
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEntityBatchRefreshMode_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEntityBatchRefreshMode_Union.IEntityBatchRefreshMode => IEntityBatchRefreshMode.Pack(builder, _o.AsIEntityBatchRefreshMode()).Value, 
			IEntityBatchRefreshMode_Union.ISequenceBatchRefresh => ISequenceBatchRefresh.Pack(builder, _o.AsISequenceBatchRefresh()).Value, 
			IEntityBatchRefreshMode_Union.IRandomBatchRefresh => IRandomBatchRefresh.Pack(builder, _o.AsIRandomBatchRefresh()).Value, 
			IEntityBatchRefreshMode_Union.IRandomBatchPoolRefresh => IRandomBatchPoolRefresh.Pack(builder, _o.AsIRandomBatchPoolRefresh()).Value, 
			_ => 0, 
		};
	}
}
