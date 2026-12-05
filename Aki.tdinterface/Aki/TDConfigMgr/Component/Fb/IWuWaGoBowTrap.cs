using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoBowTrap : IWuWaGoEntityBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoBowTrap Instance;

	public override EWuWaGoEntityType Type => (EWuWaGoEntityType)Instance.Type;

	public static IWuWaGoBowTrap Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoBowTrap? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoBowTrap
		{
			Instance = instance.Value
		};
	}
}
