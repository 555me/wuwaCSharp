using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IToggleAirWallType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IToggleAirWallType Instance;

	public virtual EToggleAirWall Type => (EToggleAirWall)Instance.Type;

	public static IToggleAirWallType Create(Aki.UniverseEditor.Interface.Fbs.Action.IToggleAirWallType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IToggleAirWallType
		{
			Instance = instance.Value
		};
	}
}
