using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAirWallChannelSpawnMode : IAirWallSpawnMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAirWallChannelSpawnMode Instance;

	private IAirWallCirclePipeStyle? _SpawnStyleCache;

	private bool _SpawnStyleInited;

	public override EAirWallSpawnMode Type => (EAirWallSpawnMode)Instance.Type;

	public virtual IAirWallCirclePipeStyle SpawnStyle
	{
		get
		{
			if (_SpawnStyleInited)
			{
				return _SpawnStyleCache;
			}
			_SpawnStyleInited = true;
			_SpawnStyleCache = IAirWallCirclePipeStyle.Create(Instance.SpawnStyle);
			return _SpawnStyleCache;
		}
	}

	public static IAirWallChannelSpawnMode Create(Aki.UniverseEditor.Interface.Fbs.Component.IAirWallChannelSpawnMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAirWallChannelSpawnMode
		{
			Instance = instance.Value
		};
	}
}
