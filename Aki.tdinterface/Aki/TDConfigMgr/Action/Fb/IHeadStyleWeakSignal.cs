using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHeadStyleWeakSignal : IHeadStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHeadStyleWeakSignal Instance;

	public override EHeadStyle Type => (EHeadStyle)Instance.Type;

	public static IHeadStyleWeakSignal Create(Aki.UniverseEditor.Interface.Fbs.Action.IHeadStyleWeakSignal? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHeadStyleWeakSignal
		{
			Instance = instance.Value
		};
	}
}
