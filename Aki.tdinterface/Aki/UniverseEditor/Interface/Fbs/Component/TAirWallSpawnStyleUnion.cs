using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TAirWallSpawnStyleUnion
{
	public TAirWallSpawnStyle Type { get; set; }

	public object Value { get; set; }

	public TAirWallSpawnStyleUnion()
	{
		Type = TAirWallSpawnStyle.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAirWallAlongSplineStyleT AsIAirWallAlongSplineStyle()
	{
		return As<IAirWallAlongSplineStyleT>();
	}

	public static TAirWallSpawnStyleUnion FromIAirWallAlongSplineStyle(IAirWallAlongSplineStyleT _iairwallalongsplinestyle)
	{
		return new TAirWallSpawnStyleUnion
		{
			Type = TAirWallSpawnStyle.IAirWallAlongSplineStyle,
			Value = _iairwallalongsplinestyle
		};
	}

	public IAirWallBothSidesStyleT AsIAirWallBothSidesStyle()
	{
		return As<IAirWallBothSidesStyleT>();
	}

	public static TAirWallSpawnStyleUnion FromIAirWallBothSidesStyle(IAirWallBothSidesStyleT _iairwallbothsidesstyle)
	{
		return new TAirWallSpawnStyleUnion
		{
			Type = TAirWallSpawnStyle.IAirWallBothSidesStyle,
			Value = _iairwallbothsidesstyle
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAirWallSpawnStyleUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAirWallSpawnStyle.IAirWallAlongSplineStyle => IAirWallAlongSplineStyle.Pack(builder, _o.AsIAirWallAlongSplineStyle()).Value, 
			TAirWallSpawnStyle.IAirWallBothSidesStyle => IAirWallBothSidesStyle.Pack(builder, _o.AsIAirWallBothSidesStyle()).Value, 
			_ => 0, 
		};
	}
}
