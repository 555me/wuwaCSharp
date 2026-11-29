using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ToggleTimerPauseState : ActionParams
{
	private IToggleTimerPauseState Instance;

	public virtual ETimerType TimerType => (ETimerType)Instance.TimerType;

	public virtual bool IsPause => Instance.IsPause;

	public static ToggleTimerPauseState Create(IToggleTimerPauseState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ToggleTimerPauseState
		{
			Instance = instance.Value
		};
	}
}
