using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IComparedAlertValueType_UnionUnion
{
	public IComparedAlertValueType_Union Type { get; set; }

	public object Value { get; set; }

	public IComparedAlertValueType_UnionUnion()
	{
		Type = IComparedAlertValueType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IComparedAlertValueTypeT AsIComparedAlertValueType()
	{
		return As<IComparedAlertValueTypeT>();
	}

	public static IComparedAlertValueType_UnionUnion FromIComparedAlertValueType(IComparedAlertValueTypeT _icomparedalertvaluetype)
	{
		return new IComparedAlertValueType_UnionUnion
		{
			Type = IComparedAlertValueType_Union.IComparedAlertValueType,
			Value = _icomparedalertvaluetype
		};
	}

	public ICompareMinAlertValueT AsICompareMinAlertValue()
	{
		return As<ICompareMinAlertValueT>();
	}

	public static IComparedAlertValueType_UnionUnion FromICompareMinAlertValue(ICompareMinAlertValueT _icompareminalertvalue)
	{
		return new IComparedAlertValueType_UnionUnion
		{
			Type = IComparedAlertValueType_Union.ICompareMinAlertValue,
			Value = _icompareminalertvalue
		};
	}

	public ICompareMaxAlertValueT AsICompareMaxAlertValue()
	{
		return As<ICompareMaxAlertValueT>();
	}

	public static IComparedAlertValueType_UnionUnion FromICompareMaxAlertValue(ICompareMaxAlertValueT _icomparemaxalertvalue)
	{
		return new IComparedAlertValueType_UnionUnion
		{
			Type = IComparedAlertValueType_Union.ICompareMaxAlertValue,
			Value = _icomparemaxalertvalue
		};
	}

	public ICompareCustomAlertValueT AsICompareCustomAlertValue()
	{
		return As<ICompareCustomAlertValueT>();
	}

	public static IComparedAlertValueType_UnionUnion FromICompareCustomAlertValue(ICompareCustomAlertValueT _icomparecustomalertvalue)
	{
		return new IComparedAlertValueType_UnionUnion
		{
			Type = IComparedAlertValueType_Union.ICompareCustomAlertValue,
			Value = _icomparecustomalertvalue
		};
	}

	public static int Pack(FlatBufferBuilder builder, IComparedAlertValueType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IComparedAlertValueType_Union.IComparedAlertValueType => IComparedAlertValueType.Pack(builder, _o.AsIComparedAlertValueType()).Value, 
			IComparedAlertValueType_Union.ICompareMinAlertValue => ICompareMinAlertValue.Pack(builder, _o.AsICompareMinAlertValue()).Value, 
			IComparedAlertValueType_Union.ICompareMaxAlertValue => ICompareMaxAlertValue.Pack(builder, _o.AsICompareMaxAlertValue()).Value, 
			IComparedAlertValueType_Union.ICompareCustomAlertValue => ICompareCustomAlertValue.Pack(builder, _o.AsICompareCustomAlertValue()).Value, 
			_ => 0, 
		};
	}
}
