using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAirWallSpawnMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAirWallSpawnMode Instance;

	public virtual EAirWallSpawnMode Type => (EAirWallSpawnMode)Instance.Type;

	public static IAirWallSpawnMode Create(Aki.UniverseEditor.Interface.Fbs.Component.IAirWallSpawnMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAirWallSpawnMode
		{
			Instance = instance.Value
		};
	}
}
