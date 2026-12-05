using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISummonEntityType_UnionUnion
{
	public ISummonEntityType_Union Type { get; set; }

	public object Value { get; set; }

	public ISummonEntityType_UnionUnion()
	{
		Type = ISummonEntityType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISummonEntityTypeT AsISummonEntityType()
	{
		return As<ISummonEntityTypeT>();
	}

	public static ISummonEntityType_UnionUnion FromISummonEntityType(ISummonEntityTypeT _isummonentitytype)
	{
		return new ISummonEntityType_UnionUnion
		{
			Type = ISummonEntityType_Union.ISummonEntityType,
			Value = _isummonentitytype
		};
	}

	public ISummonVehicleT AsISummonVehicle()
	{
		return As<ISummonVehicleT>();
	}

	public static ISummonEntityType_UnionUnion FromISummonVehicle(ISummonVehicleT _isummonvehicle)
	{
		return new ISummonEntityType_UnionUnion
		{
			Type = ISummonEntityType_Union.ISummonVehicle,
			Value = _isummonvehicle
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISummonEntityType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISummonEntityType_Union.ISummonEntityType => ISummonEntityType.Pack(builder, _o.AsISummonEntityType()).Value, 
			ISummonEntityType_Union.ISummonVehicle => ISummonVehicle.Pack(builder, _o.AsISummonVehicle()).Value, 
			_ => 0, 
		};
	}
}
