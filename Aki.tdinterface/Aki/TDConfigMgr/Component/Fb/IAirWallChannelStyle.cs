using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAirWallChannelStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAirWallChannelStyle Instance;

	public virtual EAirWallChannelStyle Type => (EAirWallChannelStyle)Instance.Type;

	public static IAirWallChannelStyle Create(Aki.UniverseEditor.Interface.Fbs.Component.IAirWallChannelStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAirWallChannelStyle
		{
			Instance = instance.Value
		};
	}
}
