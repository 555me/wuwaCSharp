using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAirWallSpawnStyle_UnionUnion
{
	public IAirWallSpawnStyle_Union Type { get; set; }

	public object Value { get; set; }

	public IAirWallSpawnStyle_UnionUnion()
	{
		Type = IAirWallSpawnStyle_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAirWallSpawnStyleT AsIAirWallSpawnStyle()
	{
		return As<IAirWallSpawnStyleT>();
	}

	public static IAirWallSpawnStyle_UnionUnion FromIAirWallSpawnStyle(IAirWallSpawnStyleT _iairwallspawnstyle)
	{
		return new IAirWallSpawnStyle_UnionUnion
		{
			Type = IAirWallSpawnStyle_Union.IAirWallSpawnStyle,
			Value = _iairwallspawnstyle
		};
	}

	public IAirWallAlongSplineStyleT AsIAirWallAlongSplineStyle()
	{
		return As<IAirWallAlongSplineStyleT>();
	}

	public static IAirWallSpawnStyle_UnionUnion FromIAirWallAlongSplineStyle(IAirWallAlongSplineStyleT _iairwallalongsplinestyle)
	{
		return new IAirWallSpawnStyle_UnionUnion
		{
			Type = IAirWallSpawnStyle_Union.IAirWallAlongSplineStyle,
			Value = _iairwallalongsplinestyle
		};
	}

	public IAirWallBothSidesStyleT AsIAirWallBothSidesStyle()
	{
		return As<IAirWallBothSidesStyleT>();
	}

	public static IAirWallSpawnStyle_UnionUnion FromIAirWallBothSidesStyle(IAirWallBothSidesStyleT _iairwallbothsidesstyle)
	{
		return new IAirWallSpawnStyle_UnionUnion
		{
			Type = IAirWallSpawnStyle_Union.IAirWallBothSidesStyle,
			Value = _iairwallbothsidesstyle
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAirWallSpawnStyle_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAirWallSpawnStyle_Union.IAirWallSpawnStyle => IAirWallSpawnStyle.Pack(builder, _o.AsIAirWallSpawnStyle()).Value, 
			IAirWallSpawnStyle_Union.IAirWallAlongSplineStyle => IAirWallAlongSplineStyle.Pack(builder, _o.AsIAirWallAlongSplineStyle()).Value, 
			IAirWallSpawnStyle_Union.IAirWallBothSidesStyle => IAirWallBothSidesStyle.Pack(builder, _o.AsIAirWallBothSidesStyle()).Value, 
			_ => 0, 
		};
	}
}
