using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowShooterConfig_UnionUnion
{
	public IFollowShooterConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IFollowShooterConfig_UnionUnion()
	{
		Type = IFollowShooterConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFollowShooterConfigT AsIFollowShooterConfig()
	{
		return As<IFollowShooterConfigT>();
	}

	public static IFollowShooterConfig_UnionUnion FromIFollowShooterConfig(IFollowShooterConfigT _ifollowshooterconfig)
	{
		return new IFollowShooterConfig_UnionUnion
		{
			Type = IFollowShooterConfig_Union.IFollowShooterConfig,
			Value = _ifollowshooterconfig
		};
	}

	public IFollowShooterJellyFishConfigT AsIFollowShooterJellyFishConfig()
	{
		return As<IFollowShooterJellyFishConfigT>();
	}

	public static IFollowShooterConfig_UnionUnion FromIFollowShooterJellyFishConfig(IFollowShooterJellyFishConfigT _ifollowshooterjellyfishconfig)
	{
		return new IFollowShooterConfig_UnionUnion
		{
			Type = IFollowShooterConfig_Union.IFollowShooterJellyFishConfig,
			Value = _ifollowshooterjellyfishconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFollowShooterConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFollowShooterConfig_Union.IFollowShooterConfig => IFollowShooterConfig.Pack(builder, _o.AsIFollowShooterConfig()).Value, 
			IFollowShooterConfig_Union.IFollowShooterJellyFishConfig => IFollowShooterJellyFishConfig.Pack(builder, _o.AsIFollowShooterJellyFishConfig()).Value, 
			_ => 0, 
		};
	}
}
