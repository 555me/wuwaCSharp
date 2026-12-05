using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class UnLimitPlayerOperation : ActionParams
{
	private IUnLimitPlayerOperation Instance;

	public static UnLimitPlayerOperation Create(IUnLimitPlayerOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new UnLimitPlayerOperation
		{
			Instance = instance.Value
		};
	}
}
