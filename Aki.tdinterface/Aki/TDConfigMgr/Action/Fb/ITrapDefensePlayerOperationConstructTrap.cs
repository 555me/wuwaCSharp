using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITrapDefensePlayerOperationConstructTrap : ITrapDefensePlayerOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITrapDefensePlayerOperationConstructTrap Instance;

	public override ETrapDefensePlayerOperationType Type => (ETrapDefensePlayerOperationType)Instance.Type;

	public static ITrapDefensePlayerOperationConstructTrap Create(Aki.UniverseEditor.Interface.Fbs.Action.ITrapDefensePlayerOperationConstructTrap? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrapDefensePlayerOperationConstructTrap
		{
			Instance = instance.Value
		};
	}
}
