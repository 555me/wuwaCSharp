using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeTimer : ActionParams
{
	private IChangeTimer Instance;

	private Aki.TDConfigMgr.Action.IChangeTimerType _ChangeTypeCache;

	private bool _ChangeTypeInited;

	public virtual ETimerType TimerType => (ETimerType)Instance.TimerType;

	public virtual Aki.TDConfigMgr.Action.IChangeTimerType ChangeType
	{
		get
		{
			if (_ChangeTypeInited)
			{
				return _ChangeTypeCache;
			}
			_ChangeTypeInited = true;
			_ChangeTypeCache = ActionReadHelper.ReadChangeTimer_ChangeType(Instance);
			return _ChangeTypeCache;
		}
	}

	public static ChangeTimer Create(IChangeTimer? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeTimer
		{
			Instance = instance.Value
		};
	}
}
