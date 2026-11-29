using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PerformAiHideSelf : ActionParams
{
	private IPerformAiHideSelf Instance;

	public static PerformAiHideSelf Create(IPerformAiHideSelf? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PerformAiHideSelf
		{
			Instance = instance.Value
		};
	}
}
