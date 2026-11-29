using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableMoveOperation : IMoveOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableMoveOperation Instance;

	public override EMoveOperationType Type => (EMoveOperationType)Instance.Type;

	public static IEnableMoveOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableMoveOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableMoveOperation
		{
			Instance = instance.Value
		};
	}
}
