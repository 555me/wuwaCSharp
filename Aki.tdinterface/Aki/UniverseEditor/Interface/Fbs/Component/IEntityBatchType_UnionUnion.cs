using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityBatchType_UnionUnion
{
	public IEntityBatchType_Union Type { get; set; }

	public object Value { get; set; }

	public IEntityBatchType_UnionUnion()
	{
		Type = IEntityBatchType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEntityBatchTypeT AsIEntityBatchType()
	{
		return As<IEntityBatchTypeT>();
	}

	public static IEntityBatchType_UnionUnion FromIEntityBatchType(IEntityBatchTypeT _ientitybatchtype)
	{
		return new IEntityBatchType_UnionUnion
		{
			Type = IEntityBatchType_Union.IEntityBatchType,
			Value = _ientitybatchtype
		};
	}

	public IEntityListBatchT AsIEntityListBatch()
	{
		return As<IEntityListBatchT>();
	}

	public static IEntityBatchType_UnionUnion FromIEntityListBatch(IEntityListBatchT _ientitylistbatch)
	{
		return new IEntityBatchType_UnionUnion
		{
			Type = IEntityBatchType_Union.IEntityListBatch,
			Value = _ientitylistbatch
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEntityBatchType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEntityBatchType_Union.IEntityBatchType => IEntityBatchType.Pack(builder, _o.AsIEntityBatchType()).Value, 
			IEntityBatchType_Union.IEntityListBatch => IEntityListBatch.Pack(builder, _o.AsIEntityListBatch()).Value, 
			_ => 0, 
		};
	}
}
