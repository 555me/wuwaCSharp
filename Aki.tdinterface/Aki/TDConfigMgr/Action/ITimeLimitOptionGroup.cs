using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITimeLimitOptionGroup
{
	protected Aki.TDConfigMgr.Action.Fb.ITimeLimitOptionGroup? FbInstance;

	protected ITimeLimitOptionGroup_SetValue? PocoInterface;

	private ITimeLimitOptionGroupDefault _StyleCache;

	private bool _StyleInited;

	public virtual ITimeLimitOptionGroupDefault Style
	{
		get
		{
			if (_StyleInited)
			{
				return _StyleCache;
			}
			_StyleInited = true;
			if (FbInstance != null)
			{
				_StyleCache = ITimeLimitOptionGroupDefault.Create(FbInstance.Style);
			}
			else
			{
				_StyleCache = PocoInterface?.Style;
			}
			return _StyleCache;
		}
		set
		{
			GetOrCreatePoco().Style = value;
			_StyleInited = false;
		}
	}

	private ITimeLimitOptionGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimeLimitOptionGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimeLimitOptionGroup_SetValue());
	}

	public static ITimeLimitOptionGroup Create(Aki.TDConfigMgr.Action.Fb.ITimeLimitOptionGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimeLimitOptionGroup
		{
			FbInstance = instance
		};
	}

	public static ITimeLimitOptionGroup CreateFromSetValue(ITimeLimitOptionGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimeLimitOptionGroup
		{
			PocoInterface = value
		};
	}

	public ITimeLimitOptionGroup_SetValue ToSetValue()
	{
		return new ITimeLimitOptionGroup_SetValue
		{
			Style = Style
		};
	}
}
