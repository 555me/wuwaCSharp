using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class CommonTip2 : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.CommonTip2? FbInstance;

	protected CommonTip2_SetValue? PocoInterface;

	private ICommonTip2PrepareCountdown _TipOptionCache;

	private bool _TipOptionInited;

	public virtual ICommonTip2PrepareCountdown TipOption
	{
		get
		{
			if (_TipOptionInited)
			{
				return _TipOptionCache;
			}
			_TipOptionInited = true;
			if (FbInstance != null)
			{
				_TipOptionCache = ICommonTip2PrepareCountdown.Create(FbInstance.TipOption);
			}
			else
			{
				_TipOptionCache = PocoInterface?.TipOption;
			}
			return _TipOptionCache;
		}
		set
		{
			GetOrCreatePoco().TipOption = value;
			_TipOptionInited = false;
		}
	}

	private CommonTip2_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CommonTip2 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CommonTip2_SetValue());
	}

	public static CommonTip2 Create(Aki.TDConfigMgr.Action.Fb.CommonTip2? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CommonTip2
		{
			FbInstance = instance
		};
	}

	public static CommonTip2 CreateFromSetValue(CommonTip2_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CommonTip2
		{
			PocoInterface = value
		};
	}

	public CommonTip2_SetValue ToSetValue()
	{
		return new CommonTip2_SetValue
		{
			TipOption = TipOption
		};
	}
}
