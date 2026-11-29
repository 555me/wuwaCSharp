using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDestroySummonedEntitiesType_UnionUnion
{
	public IDestroySummonedEntitiesType_Union Type { get; set; }

	public object Value { get; set; }

	public IDestroySummonedEntitiesType_UnionUnion()
	{
		Type = IDestroySummonedEntitiesType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDestroySummonedEntitiesTypeT AsIDestroySummonedEntitiesType()
	{
		return As<IDestroySummonedEntitiesTypeT>();
	}

	public static IDestroySummonedEntitiesType_UnionUnion FromIDestroySummonedEntitiesType(IDestroySummonedEntitiesTypeT _idestroysummonedentitiestype)
	{
		return new IDestroySummonedEntitiesType_UnionUnion
		{
			Type = IDestroySummonedEntitiesType_Union.IDestroySummonedEntitiesType,
			Value = _idestroysummonedentitiestype
		};
	}

	public IDestroySummonedVehicleT AsIDestroySummonedVehicle()
	{
		return As<IDestroySummonedVehicleT>();
	}

	public static IDestroySummonedEntitiesType_UnionUnion FromIDestroySummonedVehicle(IDestroySummonedVehicleT _idestroysummonedvehicle)
	{
		return new IDestroySummonedEntitiesType_UnionUnion
		{
			Type = IDestroySummonedEntitiesType_Union.IDestroySummonedVehicle,
			Value = _idestroysummonedvehicle
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDestroySummonedEntitiesType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDestroySummonedEntitiesType_Union.IDestroySummonedEntitiesType => IDestroySummonedEntitiesType.Pack(builder, _o.AsIDestroySummonedEntitiesType()).Value, 
			IDestroySummonedEntitiesType_Union.IDestroySummonedVehicle => IDestroySummonedVehicle.Pack(builder, _o.AsIDestroySummonedVehicle()).Value, 
			_ => 0, 
		};
	}
}
