using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAirWallWholeSpawnMode : IAirWallSpawnMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAirWallWholeSpawnMode Instance;

	private Aki.TDConfigMgr.Component.IAirWallSpawnStyle _SpawnStyleCache;

	private bool _SpawnStyleInited;

	public override EAirWallSpawnMode Type => (EAirWallSpawnMode)Instance.Type;

	public virtual Aki.TDConfigMgr.Component.IAirWallSpawnStyle SpawnStyle
	{
		get
		{
			if (_SpawnStyleInited)
			{
				return _SpawnStyleCache;
			}
			_SpawnStyleInited = true;
			_SpawnStyleCache = ComponentReadHelper.ReadIAirWallWholeSpawnMode_SpawnStyle(Instance);
			return _SpawnStyleCache;
		}
	}

	public virtual float Thickness => Instance.Thickness;

	public virtual float Height => Instance.Height;

	public virtual float Depth => Instance.Depth;

	public static IAirWallWholeSpawnMode Create(Aki.UniverseEditor.Interface.Fbs.Component.IAirWallWholeSpawnMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAirWallWholeSpawnMode
		{
			Instance = instance.Value
		};
	}
}
