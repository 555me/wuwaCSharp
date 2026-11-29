using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAirWallSpawnMode_UnionUnion
{
	public IAirWallSpawnMode_Union Type { get; set; }

	public object Value { get; set; }

	public IAirWallSpawnMode_UnionUnion()
	{
		Type = IAirWallSpawnMode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAirWallSpawnModeT AsIAirWallSpawnMode()
	{
		return As<IAirWallSpawnModeT>();
	}

	public static IAirWallSpawnMode_UnionUnion FromIAirWallSpawnMode(IAirWallSpawnModeT _iairwallspawnmode)
	{
		return new IAirWallSpawnMode_UnionUnion
		{
			Type = IAirWallSpawnMode_Union.IAirWallSpawnMode,
			Value = _iairwallspawnmode
		};
	}

	public IAirWallWholeSpawnModeT AsIAirWallWholeSpawnMode()
	{
		return As<IAirWallWholeSpawnModeT>();
	}

	public static IAirWallSpawnMode_UnionUnion FromIAirWallWholeSpawnMode(IAirWallWholeSpawnModeT _iairwallwholespawnmode)
	{
		return new IAirWallSpawnMode_UnionUnion
		{
			Type = IAirWallSpawnMode_Union.IAirWallWholeSpawnMode,
			Value = _iairwallwholespawnmode
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAirWallSpawnMode_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAirWallSpawnMode_Union.IAirWallSpawnMode => IAirWallSpawnMode.Pack(builder, _o.AsIAirWallSpawnMode()).Value, 
			IAirWallSpawnMode_Union.IAirWallWholeSpawnMode => IAirWallWholeSpawnMode.Pack(builder, _o.AsIAirWallWholeSpawnMode()).Value, 
			_ => 0, 
		};
	}
}
