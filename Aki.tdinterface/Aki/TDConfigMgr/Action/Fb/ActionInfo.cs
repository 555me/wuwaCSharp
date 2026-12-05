using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ActionInfo
{
	private IActionInfo Instance;

	private Aki.TDConfigMgr.Action.ActionParams _ParamsCache;

	private bool _ParamsInited;

	public virtual EAction Name => (EAction)Instance.Name;

	public virtual bool? Async
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Async;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ActionParams Params
	{
		get
		{
			if (_ParamsInited)
			{
				return _ParamsCache;
			}
			_ParamsInited = true;
			_ParamsCache = ActionReadHelper.ReadActionInfo_Params(Instance);
			return _ParamsCache;
		}
	}

	public virtual int? ActionId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.ActionId;
		}
	}

	public virtual bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public virtual string? ActionGuid => Instance.ActionGuid;

	public virtual float? Timeout
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.Timeout;
		}
	}

	public virtual bool? EdLocalDisabled => null;

	public virtual string? EdNote => null;

	public static ActionInfo Create(IActionInfo? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ActionInfo
		{
			Instance = instance.Value
		};
	}
}
