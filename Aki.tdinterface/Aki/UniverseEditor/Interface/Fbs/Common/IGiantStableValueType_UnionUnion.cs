using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantStableValueType_UnionUnion
{
	public IGiantStableValueType_Union Type { get; set; }

	public object Value { get; set; }

	public IGiantStableValueType_UnionUnion()
	{
		Type = IGiantStableValueType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGiantStableValueTypeT AsIGiantStableValueType()
	{
		return As<IGiantStableValueTypeT>();
	}

	public static IGiantStableValueType_UnionUnion FromIGiantStableValueType(IGiantStableValueTypeT _igiantstablevaluetype)
	{
		return new IGiantStableValueType_UnionUnion
		{
			Type = IGiantStableValueType_Union.IGiantStableValueType,
			Value = _igiantstablevaluetype
		};
	}

	public IGiantStableValueRegionT AsIGiantStableValueRegion()
	{
		return As<IGiantStableValueRegionT>();
	}

	public static IGiantStableValueType_UnionUnion FromIGiantStableValueRegion(IGiantStableValueRegionT _igiantstablevalueregion)
	{
		return new IGiantStableValueType_UnionUnion
		{
			Type = IGiantStableValueType_Union.IGiantStableValueRegion,
			Value = _igiantstablevalueregion
		};
	}

	public IGiantStableValueTotalT AsIGiantStableValueTotal()
	{
		return As<IGiantStableValueTotalT>();
	}

	public static IGiantStableValueType_UnionUnion FromIGiantStableValueTotal(IGiantStableValueTotalT _igiantstablevaluetotal)
	{
		return new IGiantStableValueType_UnionUnion
		{
			Type = IGiantStableValueType_Union.IGiantStableValueTotal,
			Value = _igiantstablevaluetotal
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGiantStableValueType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGiantStableValueType_Union.IGiantStableValueType => IGiantStableValueType.Pack(builder, _o.AsIGiantStableValueType()).Value, 
			IGiantStableValueType_Union.IGiantStableValueRegion => IGiantStableValueRegion.Pack(builder, _o.AsIGiantStableValueRegion()).Value, 
			IGiantStableValueType_Union.IGiantStableValueTotal => IGiantStableValueTotal.Pack(builder, _o.AsIGiantStableValueTotal()).Value, 
			_ => 0, 
		};
	}
}
