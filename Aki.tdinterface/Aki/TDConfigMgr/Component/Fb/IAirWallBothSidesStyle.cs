using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAirWallBothSidesStyle : IAirWallSpawnStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAirWallBothSidesStyle Instance;

	public override EAirWallSpawnStyle Type => (EAirWallSpawnStyle)Instance.Type;

	public virtual float GapWidth => Instance.GapWidth;

	public static IAirWallBothSidesStyle Create(Aki.UniverseEditor.Interface.Fbs.Component.IAirWallBothSidesStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAirWallBothSidesStyle
		{
			Instance = instance.Value
		};
	}
}
