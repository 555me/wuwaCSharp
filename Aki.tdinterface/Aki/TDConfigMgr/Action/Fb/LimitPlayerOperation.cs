using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class LimitPlayerOperation : ActionParams
{
	private ILimitPlayerOperation Instance;

	private Aki.TDConfigMgr.Action.ILimitPlayerOption _TypeCache;

	private bool _TypeInited;

	public virtual Aki.TDConfigMgr.Action.ILimitPlayerOption Type
	{
		get
		{
			if (_TypeInited)
			{
				return _TypeCache;
			}
			_TypeInited = true;
			_TypeCache = ActionReadHelper.ReadLimitPlayerOperation_Type(Instance);
			return _TypeCache;
		}
	}

	public static LimitPlayerOperation Create(ILimitPlayerOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new LimitPlayerOperation
		{
			Instance = instance.Value
		};
	}
}
