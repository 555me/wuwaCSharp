using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITrapDefensePlayerOperationRecycleTrap : ITrapDefensePlayerOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITrapDefensePlayerOperationRecycleTrap Instance;

	public override ETrapDefensePlayerOperationType Type => (ETrapDefensePlayerOperationType)Instance.Type;

	public static ITrapDefensePlayerOperationRecycleTrap Create(Aki.UniverseEditor.Interface.Fbs.Action.ITrapDefensePlayerOperationRecycleTrap? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrapDefensePlayerOperationRecycleTrap
		{
			Instance = instance.Value
		};
	}
}
