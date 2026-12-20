using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMechaRailParkourAttackDestroyInteract : IMechaRailParkourInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMechaRailParkourAttackDestroyInteract Instance;

	public override EMechaRailParkourInteractType Type => (EMechaRailParkourInteractType)Instance.Type;

	public static IMechaRailParkourAttackDestroyInteract Create(Aki.UniverseEditor.Interface.Fbs.Component.IMechaRailParkourAttackDestroyInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechaRailParkourAttackDestroyInteract
		{
			Instance = instance.Value
		};
	}
}
