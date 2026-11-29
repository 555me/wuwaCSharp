using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICloseAirWall : IToggleAirWallType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICloseAirWall Instance;

	public override EToggleAirWall Type => (EToggleAirWall)Instance.Type;

	public static ICloseAirWall Create(Aki.UniverseEditor.Interface.Fbs.Action.ICloseAirWall? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICloseAirWall
		{
			Instance = instance.Value
		};
	}
}
