using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ToggleScanSplineEffect : ActionParams
{
	private IToggleScanSplineEffect Instance;

	public virtual ETraceSplineOptionType Type => (ETraceSplineOptionType)Instance.Type;

	public static ToggleScanSplineEffect Create(IToggleScanSplineEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ToggleScanSplineEffect
		{
			Instance = instance.Value
		};
	}
}
