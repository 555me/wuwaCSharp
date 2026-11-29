using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetAlertValueType_UnionUnion
{
	public ISetAlertValueType_Union Type { get; set; }

	public object Value { get; set; }

	public ISetAlertValueType_UnionUnion()
	{
		Type = ISetAlertValueType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetAlertValueTypeT AsISetAlertValueType()
	{
		return As<ISetAlertValueTypeT>();
	}

	public static ISetAlertValueType_UnionUnion FromISetAlertValueType(ISetAlertValueTypeT _isetalertvaluetype)
	{
		return new ISetAlertValueType_UnionUnion
		{
			Type = ISetAlertValueType_Union.ISetAlertValueType,
			Value = _isetalertvaluetype
		};
	}

	public IAddOrSubAlertValueT AsIAddOrSubAlertValue()
	{
		return As<IAddOrSubAlertValueT>();
	}

	public static ISetAlertValueType_UnionUnion FromIAddOrSubAlertValue(IAddOrSubAlertValueT _iaddorsubalertvalue)
	{
		return new ISetAlertValueType_UnionUnion
		{
			Type = ISetAlertValueType_Union.IAddOrSubAlertValue,
			Value = _iaddorsubalertvalue
		};
	}

	public ICustomAlertValueT AsICustomAlertValue()
	{
		return As<ICustomAlertValueT>();
	}

	public static ISetAlertValueType_UnionUnion FromICustomAlertValue(ICustomAlertValueT _icustomalertvalue)
	{
		return new ISetAlertValueType_UnionUnion
		{
			Type = ISetAlertValueType_Union.ICustomAlertValue,
			Value = _icustomalertvalue
		};
	}

	public IMinAlertValueT AsIMinAlertValue()
	{
		return As<IMinAlertValueT>();
	}

	public static ISetAlertValueType_UnionUnion FromIMinAlertValue(IMinAlertValueT _iminalertvalue)
	{
		return new ISetAlertValueType_UnionUnion
		{
			Type = ISetAlertValueType_Union.IMinAlertValue,
			Value = _iminalertvalue
		};
	}

	public IMaxAlertValueT AsIMaxAlertValue()
	{
		return As<IMaxAlertValueT>();
	}

	public static ISetAlertValueType_UnionUnion FromIMaxAlertValue(IMaxAlertValueT _imaxalertvalue)
	{
		return new ISetAlertValueType_UnionUnion
		{
			Type = ISetAlertValueType_Union.IMaxAlertValue,
			Value = _imaxalertvalue
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISetAlertValueType_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISetAlertValueType_Union.ISetAlertValueType => ISetAlertValueType.Pack(builder, _o.AsISetAlertValueType()).Value, 
			ISetAlertValueType_Union.IAddOrSubAlertValue => IAddOrSubAlertValue.Pack(builder, _o.AsIAddOrSubAlertValue()).Value, 
			ISetAlertValueType_Union.ICustomAlertValue => ICustomAlertValue.Pack(builder, _o.AsICustomAlertValue()).Value, 
			ISetAlertValueType_Union.IMinAlertValue => IMinAlertValue.Pack(builder, _o.AsIMinAlertValue()).Value, 
			ISetAlertValueType_Union.IMaxAlertValue => IMaxAlertValue.Pack(builder, _o.AsIMaxAlertValue()).Value, 
			_ => 0, 
		};
	}
}
