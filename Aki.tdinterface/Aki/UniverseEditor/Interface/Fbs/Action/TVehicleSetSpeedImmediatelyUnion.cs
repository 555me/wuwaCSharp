using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TVehicleSetSpeedImmediatelyUnion
{
	public TVehicleSetSpeedImmediately Type { get; set; }

	public object Value { get; set; }

	public TVehicleSetSpeedImmediatelyUnion()
	{
		Type = TVehicleSetSpeedImmediately.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetHorizontalVerticalSpeedImmediatelyT AsISetHorizontalVerticalSpeedImmediately()
	{
		return As<ISetHorizontalVerticalSpeedImmediatelyT>();
	}

	public static TVehicleSetSpeedImmediatelyUnion FromISetHorizontalVerticalSpeedImmediately(ISetHorizontalVerticalSpeedImmediatelyT _isethorizontalverticalspeedimmediately)
	{
		return new TVehicleSetSpeedImmediatelyUnion
		{
			Type = TVehicleSetSpeedImmediately.ISetHorizontalVerticalSpeedImmediately,
			Value = _isethorizontalverticalspeedimmediately
		};
	}

	public ISetTotalVehicleSpeedImmediatelyT AsISetTotalVehicleSpeedImmediately()
	{
		return As<ISetTotalVehicleSpeedImmediatelyT>();
	}

	public static TVehicleSetSpeedImmediatelyUnion FromISetTotalVehicleSpeedImmediately(ISetTotalVehicleSpeedImmediatelyT _isettotalvehiclespeedimmediately)
	{
		return new TVehicleSetSpeedImmediatelyUnion
		{
			Type = TVehicleSetSpeedImmediately.ISetTotalVehicleSpeedImmediately,
			Value = _isettotalvehiclespeedimmediately
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVehicleSetSpeedImmediatelyUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVehicleSetSpeedImmediately.ISetHorizontalVerticalSpeedImmediately => ISetHorizontalVerticalSpeedImmediately.Pack(builder, _o.AsISetHorizontalVerticalSpeedImmediately()).Value, 
			TVehicleSetSpeedImmediately.ISetTotalVehicleSpeedImmediately => ISetTotalVehicleSpeedImmediately.Pack(builder, _o.AsISetTotalVehicleSpeedImmediately()).Value, 
			_ => 0, 
		};
	}
}
