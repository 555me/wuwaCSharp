using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSetAlertValueTypeUnion
{
	public TSetAlertValueType Type { get; set; }

	public object Value { get; set; }

	public TSetAlertValueTypeUnion()
	{
		Type = TSetAlertValueType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAddOrSubAlertValueT AsIAddOrSubAlertValue()
	{
		return As<IAddOrSubAlertValueT>();
	}

	public static TSetAlertValueTypeUnion FromIAddOrSubAlertValue(IAddOrSubAlertValueT _iaddorsubalertvalue)
	{
		return new TSetAlertValueTypeUnion
		{
			Type = TSetAlertValueType.IAddOrSubAlertValue,
			Value = _iaddorsubalertvalue
		};
	}

	public ICustomAlertValueT AsICustomAlertValue()
	{
		return As<ICustomAlertValueT>();
	}

	public static TSetAlertValueTypeUnion FromICustomAlertValue(ICustomAlertValueT _icustomalertvalue)
	{
		return new TSetAlertValueTypeUnion
		{
			Type = TSetAlertValueType.ICustomAlertValue,
			Value = _icustomalertvalue
		};
	}

	public IMaxAlertValueT AsIMaxAlertValue()
	{
		return As<IMaxAlertValueT>();
	}

	public static TSetAlertValueTypeUnion FromIMaxAlertValue(IMaxAlertValueT _imaxalertvalue)
	{
		return new TSetAlertValueTypeUnion
		{
			Type = TSetAlertValueType.IMaxAlertValue,
			Value = _imaxalertvalue
		};
	}

	public IMinAlertValueT AsIMinAlertValue()
	{
		return As<IMinAlertValueT>();
	}

	public static TSetAlertValueTypeUnion FromIMinAlertValue(IMinAlertValueT _iminalertvalue)
	{
		return new TSetAlertValueTypeUnion
		{
			Type = TSetAlertValueType.IMinAlertValue,
			Value = _iminalertvalue
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSetAlertValueTypeUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSetAlertValueType.IAddOrSubAlertValue => IAddOrSubAlertValue.Pack(builder, _o.AsIAddOrSubAlertValue()).Value, 
			TSetAlertValueType.ICustomAlertValue => ICustomAlertValue.Pack(builder, _o.AsICustomAlertValue()).Value, 
			TSetAlertValueType.IMaxAlertValue => IMaxAlertValue.Pack(builder, _o.AsIMaxAlertValue()).Value, 
			TSetAlertValueType.IMinAlertValue => IMinAlertValue.Pack(builder, _o.AsIMinAlertValue()).Value, 
			_ => 0, 
		};
	}
}
