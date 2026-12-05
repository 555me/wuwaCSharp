using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTipPrepareCountdown : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipPrepareCountdown Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public static ICommonTipPrepareCountdown Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipPrepareCountdown? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTipPrepareCountdown
		{
			Instance = instance.Value
		};
	}
}
