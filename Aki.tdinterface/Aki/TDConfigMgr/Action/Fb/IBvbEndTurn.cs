using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBvbEndTurn : IBvbPlayerOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBvbEndTurn Instance;

	public override EBvbPlayerOperationType Type => (EBvbPlayerOperationType)Instance.Type;

	public static IBvbEndTurn Create(Aki.UniverseEditor.Interface.Fbs.Action.IBvbEndTurn? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBvbEndTurn
		{
			Instance = instance.Value
		};
	}
}
