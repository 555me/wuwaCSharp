using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAirWallSpawnStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAirWallSpawnStyle Instance;

	public virtual EAirWallSpawnStyle Type => (EAirWallSpawnStyle)Instance.Type;

	public static IAirWallSpawnStyle Create(Aki.UniverseEditor.Interface.Fbs.Component.IAirWallSpawnStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAirWallSpawnStyle
		{
			Instance = instance.Value
		};
	}
}
