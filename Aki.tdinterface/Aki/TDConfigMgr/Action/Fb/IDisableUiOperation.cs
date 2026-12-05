using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableUiOperation : IUiOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableUiOperation Instance;

	public override EUiOperationType Type => (EUiOperationType)Instance.Type;

	public static IDisableUiOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableUiOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableUiOperation
		{
			Instance = instance.Value
		};
	}
}
