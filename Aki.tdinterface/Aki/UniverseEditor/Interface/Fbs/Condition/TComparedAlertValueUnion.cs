using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TComparedAlertValueUnion
{
	public TComparedAlertValue Type { get; set; }

	public object Value { get; set; }

	public TComparedAlertValueUnion()
	{
		Type = TComparedAlertValue.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICompareCustomAlertValueT AsICompareCustomAlertValue()
	{
		return As<ICompareCustomAlertValueT>();
	}

	public static TComparedAlertValueUnion FromICompareCustomAlertValue(ICompareCustomAlertValueT _icomparecustomalertvalue)
	{
		return new TComparedAlertValueUnion
		{
			Type = TComparedAlertValue.ICompareCustomAlertValue,
			Value = _icomparecustomalertvalue
		};
	}

	public ICompareMaxAlertValueT AsICompareMaxAlertValue()
	{
		return As<ICompareMaxAlertValueT>();
	}

	public static TComparedAlertValueUnion FromICompareMaxAlertValue(ICompareMaxAlertValueT _icomparemaxalertvalue)
	{
		return new TComparedAlertValueUnion
		{
			Type = TComparedAlertValue.ICompareMaxAlertValue,
			Value = _icomparemaxalertvalue
		};
	}

	public ICompareMinAlertValueT AsICompareMinAlertValue()
	{
		return As<ICompareMinAlertValueT>();
	}

	public static TComparedAlertValueUnion FromICompareMinAlertValue(ICompareMinAlertValueT _icompareminalertvalue)
	{
		return new TComparedAlertValueUnion
		{
			Type = TComparedAlertValue.ICompareMinAlertValue,
			Value = _icompareminalertvalue
		};
	}

	public static int Pack(FlatBufferBuilder builder, TComparedAlertValueUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TComparedAlertValue.ICompareCustomAlertValue => ICompareCustomAlertValue.Pack(builder, _o.AsICompareCustomAlertValue()).Value, 
			TComparedAlertValue.ICompareMaxAlertValue => ICompareMaxAlertValue.Pack(builder, _o.AsICompareMaxAlertValue()).Value, 
			TComparedAlertValue.ICompareMinAlertValue => ICompareMinAlertValue.Pack(builder, _o.AsICompareMinAlertValue()).Value, 
			_ => 0, 
		};
	}
}
