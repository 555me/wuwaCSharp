using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetVehicleSpeedImmediatelyType_UnionUnion
{
	public ISetVehicleSpeedImmediatelyType_Union Type { get; set; }

	public object Value { get; set; }

	public ISetVehicleSpeedImmediatelyType_UnionUnion()
	{
		Type = ISetVehicleSpeedImmediatelyType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetVehicleSpeedImmediatelyTypeT AsISetVehicleSpeedImmediatelyType()
	{
		return As<ISetVehicleSpeedImmediatelyTypeT>();
	}

	public static ISetVehicleSpeedImmediatelyType_UnionUnion FromISetVehicleSpeedImmediatelyType(ISetVehicleSpeedImmediatelyTypeT _isetvehiclespeedimmediatelytype)
	{
		return new ISetVehicleSpeedImmediatelyType_UnionUnion
		{
			Type = ISetVehicleSpeedImmediatelyType_Union.ISetVehicleSpeedImmediatelyType,
			Value = _isetvehiclespeedimmediatelytype
		};
	}

	public ISetTotalVehicleSpeedImmediatelyT AsISetTotalVehicleSpeedImmediately()
	{
		return As<ISetTotalVehicleSpeedImmediatelyT>();
	}

	public static ISetVehicleSpeedImmediatelyType_UnionUnion FromISetTotalVehicleSpeedImmediately(ISetTotalVehicleSpeedImmediatelyT _isettotalvehiclespeedimmediately)
	{
		return new ISetVehicleSpeedImmediatelyType_UnionUnion
		{
			Type = ISetVehicleSpeedImmediatelyType_Union.ISetTotalVehicleSpeedImmediately,
			Value = _isettotalvehiclespeedimmediately
		};
	}

	public ISetHorizontalVerticalSpeedImmediatelyT AsISetHorizontalVerticalSpeedImmediately()
	{
		return As<ISetHorizontalVerticalSpeedImmediatelyT>();
	}

	public static ISetVehicleSpeedImmediatelyType_UnionUnion FromISetHorizontalVerticalSpeedImmediately(ISetHorizontalVerticalSpeedImmediatelyT _isethorizontalverticalspeedimmediately)
	{
		return new ISetVehicleSpeedImmediatelyType_UnionUnion
		{
			Type = ISetVehicleSpeedImmediatelyType_Union.ISetHorizontalVerticalSpeedImmediately,
			Value = _isethorizontalverticalspeedimmediately
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISetVehicleSpeedImmediatelyType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISetVehicleSpeedImmediatelyType_Union.ISetVehicleSpeedImmediatelyType => ISetVehicleSpeedImmediatelyType.Pack(builder, _o.AsISetVehicleSpeedImmediatelyType()).Value, 
			ISetVehicleSpeedImmediatelyType_Union.ISetTotalVehicleSpeedImmediately => ISetTotalVehicleSpeedImmediately.Pack(builder, _o.AsISetTotalVehicleSpeedImmediately()).Value, 
			ISetVehicleSpeedImmediatelyType_Union.ISetHorizontalVerticalSpeedImmediately => ISetHorizontalVerticalSpeedImmediately.Pack(builder, _o.AsISetHorizontalVerticalSpeedImmediately()).Value, 
			_ => 0, 
		};
	}
}
