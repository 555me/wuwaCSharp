using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMechaRailParkourInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMechaRailParkourInteractType Instance;

	public virtual EMechaRailParkourInteractType Type => (EMechaRailParkourInteractType)Instance.Type;

	public static IMechaRailParkourInteractType Create(Aki.UniverseEditor.Interface.Fbs.Component.IMechaRailParkourInteractType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechaRailParkourInteractType
		{
			Instance = instance.Value
		};
	}
}
