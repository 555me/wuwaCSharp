using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AvgShakeUi : ActionParams
{
	private IAvgShakeUi Instance;

	public virtual EAvgShakeUiIntensity Intensity => (EAvgShakeUiIntensity)Instance.Intensity;

	public virtual int RepeatCount => Instance.RepeatCount;

	public static AvgShakeUi Create(IAvgShakeUi? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AvgShakeUi
		{
			Instance = instance.Value
		};
	}
}
