using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class InfrActivityUpgradeInfrastructure : ActionParams
{
	private IInfrActivityUpgradeInfrastructure Instance;

	public virtual int Level => Instance.Level;

	public static InfrActivityUpgradeInfrastructure Create(IInfrActivityUpgradeInfrastructure? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new InfrActivityUpgradeInfrastructure
		{
			Instance = instance.Value
		};
	}
}
