using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class Invoke : ActionParams
{
	private IInvoke Instance;

	private ActionInfo? _ActionInfoCache;

	private bool _ActionInfoInited;

	public virtual int Who => Instance.Who;

	public virtual ActionInfo ActionInfo
	{
		get
		{
			if (_ActionInfoInited)
			{
				return _ActionInfoCache;
			}
			_ActionInfoInited = true;
			_ActionInfoCache = ActionInfo.Create(Instance.ActionInfo);
			return _ActionInfoCache;
		}
	}

	public static Invoke Create(IInvoke? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new Invoke
		{
			Instance = instance.Value
		};
	}
}
