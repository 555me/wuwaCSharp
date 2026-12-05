using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class LiveSetUi : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.LiveSetUi? FbInstance;

	protected LiveSetUi_SetValue? PocoInterface;

	public virtual ILiveUiConfig UiConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiConfig;
			}
			return PocoInterface?.UiConfig;
		}
		set
		{
			GetOrCreatePoco().UiConfig = value;
		}
	}

	private LiveSetUi_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("LiveSetUi 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new LiveSetUi_SetValue());
	}

	public static LiveSetUi Create(Aki.TDConfigMgr.Action.Fb.LiveSetUi? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new LiveSetUi
		{
			FbInstance = instance
		};
	}

	public static LiveSetUi CreateFromSetValue(LiveSetUi_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new LiveSetUi
		{
			PocoInterface = value
		};
	}

	public LiveSetUi_SetValue ToSetValue()
	{
		return new LiveSetUi_SetValue
		{
			UiConfig = UiConfig
		};
	}
}
