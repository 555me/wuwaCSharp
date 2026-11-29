using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TElementalRangeUnion
{
	public TElementalRange Type { get; set; }

	public object Value { get; set; }

	public TElementalRangeUnion()
	{
		Type = TElementalRange.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBaseShapeElementalRangeT AsIBaseShapeElementalRange()
	{
		return As<IBaseShapeElementalRangeT>();
	}

	public static TElementalRangeUnion FromIBaseShapeElementalRange(IBaseShapeElementalRangeT _ibaseshapeelementalrange)
	{
		return new TElementalRangeUnion
		{
			Type = TElementalRange.IBaseShapeElementalRange,
			Value = _ibaseshapeelementalrange
		};
	}

	public ITransportBoxElementalRangeT AsITransportBoxElementalRange()
	{
		return As<ITransportBoxElementalRangeT>();
	}

	public static TElementalRangeUnion FromITransportBoxElementalRange(ITransportBoxElementalRangeT _itransportboxelementalrange)
	{
		return new TElementalRangeUnion
		{
			Type = TElementalRange.ITransportBoxElementalRange,
			Value = _itransportboxelementalrange
		};
	}

	public static int Pack(FlatBufferBuilder builder, TElementalRangeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TElementalRange.IBaseShapeElementalRange => IBaseShapeElementalRange.Pack(builder, _o.AsIBaseShapeElementalRange()).Value, 
			TElementalRange.ITransportBoxElementalRange => ITransportBoxElementalRange.Pack(builder, _o.AsITransportBoxElementalRange()).Value, 
			_ => 0, 
		};
	}
}
