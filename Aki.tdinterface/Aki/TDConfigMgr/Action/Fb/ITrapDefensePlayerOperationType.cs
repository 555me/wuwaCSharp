using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITrapDefensePlayerOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITrapDefensePlayerOperationType Instance;

	public virtual ETrapDefensePlayerOperationType Type => (ETrapDefensePlayerOperationType)Instance.Type;

	public static ITrapDefensePlayerOperationType Create(Aki.UniverseEditor.Interface.Fbs.Action.ITrapDefensePlayerOperationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrapDefensePlayerOperationType
		{
			Instance = instance.Value
		};
	}
}
