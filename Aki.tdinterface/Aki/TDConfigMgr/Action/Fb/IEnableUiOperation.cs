using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableUiOperation : IUiOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableUiOperation Instance;

	public override EUiOperationType Type => (EUiOperationType)Instance.Type;

	public static IEnableUiOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableUiOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableUiOperation
		{
			Instance = instance.Value
		};
	}
}
