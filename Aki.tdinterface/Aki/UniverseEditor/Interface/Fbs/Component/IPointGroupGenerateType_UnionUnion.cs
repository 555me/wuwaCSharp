using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPointGroupGenerateType_UnionUnion
{
	public IPointGroupGenerateType_Union Type { get; set; }

	public object Value { get; set; }

	public IPointGroupGenerateType_UnionUnion()
	{
		Type = IPointGroupGenerateType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPointGroupGenerateTypeT AsIPointGroupGenerateType()
	{
		return As<IPointGroupGenerateTypeT>();
	}

	public static IPointGroupGenerateType_UnionUnion FromIPointGroupGenerateType(IPointGroupGenerateTypeT _ipointgroupgeneratetype)
	{
		return new IPointGroupGenerateType_UnionUnion
		{
			Type = IPointGroupGenerateType_Union.IPointGroupGenerateType,
			Value = _ipointgroupgeneratetype
		};
	}

	public IPointGroupByLayerT AsIPointGroupByLayer()
	{
		return As<IPointGroupByLayerT>();
	}

	public static IPointGroupGenerateType_UnionUnion FromIPointGroupByLayer(IPointGroupByLayerT _ipointgroupbylayer)
	{
		return new IPointGroupGenerateType_UnionUnion
		{
			Type = IPointGroupGenerateType_Union.IPointGroupByLayer,
			Value = _ipointgroupbylayer
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPointGroupGenerateType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPointGroupGenerateType_Union.IPointGroupGenerateType => IPointGroupGenerateType.Pack(builder, _o.AsIPointGroupGenerateType()).Value, 
			IPointGroupGenerateType_Union.IPointGroupByLayer => IPointGroupByLayer.Pack(builder, _o.AsIPointGroupByLayer()).Value, 
			_ => 0, 
		};
	}
}
