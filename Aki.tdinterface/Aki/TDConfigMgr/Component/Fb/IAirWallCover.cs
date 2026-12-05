using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAirWallCover
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAirWallCover Instance;

	public virtual float Height => Instance.Height;

	public static IAirWallCover Create(Aki.UniverseEditor.Interface.Fbs.Component.IAirWallCover? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAirWallCover
		{
			Instance = instance.Value
		};
	}
}
