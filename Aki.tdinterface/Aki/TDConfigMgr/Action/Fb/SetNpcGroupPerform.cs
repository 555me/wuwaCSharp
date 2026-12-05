using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetNpcGroupPerform : ActionParams
{
	private ISetNpcGroupPerform Instance;

	private Aki.TDConfigMgr.Action.ISetNpcGroupPerformType _PerformTypeCache;

	private bool _PerformTypeInited;

	public virtual string Key => Instance.Key;

	public virtual Aki.TDConfigMgr.Action.ISetNpcGroupPerformType PerformType
	{
		get
		{
			if (_PerformTypeInited)
			{
				return _PerformTypeCache;
			}
			_PerformTypeInited = true;
			_PerformTypeCache = ActionReadHelper.ReadSetNpcGroupPerform_PerformType(Instance);
			return _PerformTypeCache;
		}
	}

	public virtual bool? IsWaitActionFinish
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsWaitActionFinish;
		}
	}

	public static SetNpcGroupPerform Create(ISetNpcGroupPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetNpcGroupPerform
		{
			Instance = instance.Value
		};
	}
}
