using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IElementalRangeTypeBase_UnionUnion
{
	public IElementalRangeTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IElementalRangeTypeBase_UnionUnion()
	{
		Type = IElementalRangeTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IElementalRangeTypeBaseT AsIElementalRangeTypeBase()
	{
		return As<IElementalRangeTypeBaseT>();
	}

	public static IElementalRangeTypeBase_UnionUnion FromIElementalRangeTypeBase(IElementalRangeTypeBaseT _ielementalrangetypebase)
	{
		return new IElementalRangeTypeBase_UnionUnion
		{
			Type = IElementalRangeTypeBase_Union.IElementalRangeTypeBase,
			Value = _ielementalrangetypebase
		};
	}

	public IBaseShapeElementalRangeT AsIBaseShapeElementalRange()
	{
		return As<IBaseShapeElementalRangeT>();
	}

	public static IElementalRangeTypeBase_UnionUnion FromIBaseShapeElementalRange(IBaseShapeElementalRangeT _ibaseshapeelementalrange)
	{
		return new IElementalRangeTypeBase_UnionUnion
		{
			Type = IElementalRangeTypeBase_Union.IBaseShapeElementalRange,
			Value = _ibaseshapeelementalrange
		};
	}

	public ITransportBoxElementalRangeT AsITransportBoxElementalRange()
	{
		return As<ITransportBoxElementalRangeT>();
	}

	public static IElementalRangeTypeBase_UnionUnion FromITransportBoxElementalRange(ITransportBoxElementalRangeT _itransportboxelementalrange)
	{
		return new IElementalRangeTypeBase_UnionUnion
		{
			Type = IElementalRangeTypeBase_Union.ITransportBoxElementalRange,
			Value = _itransportboxelementalrange
		};
	}

	public static int Pack(FlatBufferBuilder builder, IElementalRangeTypeBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IElementalRangeTypeBase_Union.IElementalRangeTypeBase => IElementalRangeTypeBase.Pack(builder, _o.AsIElementalRangeTypeBase()).Value, 
			IElementalRangeTypeBase_Union.IBaseShapeElementalRange => IBaseShapeElementalRange.Pack(builder, _o.AsIBaseShapeElementalRange()).Value, 
			IElementalRangeTypeBase_Union.ITransportBoxElementalRange => ITransportBoxElementalRange.Pack(builder, _o.AsITransportBoxElementalRange()).Value, 
			_ => 0, 
		};
	}
}
