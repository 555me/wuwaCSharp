using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TGiantStableValueUnion
{
	public TGiantStableValue Type { get; set; }

	public object Value { get; set; }

	public TGiantStableValueUnion()
	{
		Type = TGiantStableValue.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGiantStableValueRegionT AsIGiantStableValueRegion()
	{
		return As<IGiantStableValueRegionT>();
	}

	public static TGiantStableValueUnion FromIGiantStableValueRegion(IGiantStableValueRegionT _igiantstablevalueregion)
	{
		return new TGiantStableValueUnion
		{
			Type = TGiantStableValue.IGiantStableValueRegion,
			Value = _igiantstablevalueregion
		};
	}

	public IGiantStableValueTotalT AsIGiantStableValueTotal()
	{
		return As<IGiantStableValueTotalT>();
	}

	public static TGiantStableValueUnion FromIGiantStableValueTotal(IGiantStableValueTotalT _igiantstablevaluetotal)
	{
		return new TGiantStableValueUnion
		{
			Type = TGiantStableValue.IGiantStableValueTotal,
			Value = _igiantstablevaluetotal
		};
	}

	public static int Pack(FlatBufferBuilder builder, TGiantStableValueUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TGiantStableValue.IGiantStableValueRegion => IGiantStableValueRegion.Pack(builder, _o.AsIGiantStableValueRegion()).Value, 
			TGiantStableValue.IGiantStableValueTotal => IGiantStableValueTotal.Pack(builder, _o.AsIGiantStableValueTotal()).Value, 
			_ => 0, 
		};
	}
}
