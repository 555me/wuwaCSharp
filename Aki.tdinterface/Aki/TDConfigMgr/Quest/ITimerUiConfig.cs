using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITimerUiConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.ITimerUiConfig? FbInstance;

	protected ITimerUiConfig_SetValue? PocoInterface;

	public virtual ETimerUiType UiType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiType;
			}
			if (PocoInterface == null)
			{
				return ETimerUiType.Default;
			}
			return PocoInterface.UiType;
		}
		set
		{
			GetOrCreatePoco().UiType = value;
		}
	}

	public virtual string? TidTitle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidTitle;
			}
			return PocoInterface?.TidTitle;
		}
		set
		{
			GetOrCreatePoco().TidTitle = value;
		}
	}

	public virtual string? EdTidTitle
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidTitle;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidTitle = value;
		}
	}

	private ITimerUiConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimerUiConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimerUiConfig_SetValue());
	}

	public static ITimerUiConfig Create(Aki.TDConfigMgr.Quest.Fb.ITimerUiConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimerUiConfig
		{
			FbInstance = instance
		};
	}

	public static ITimerUiConfig CreateFromSetValue(ITimerUiConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimerUiConfig
		{
			PocoInterface = value
		};
	}

	public ITimerUiConfig_SetValue ToSetValue()
	{
		return new ITimerUiConfig_SetValue
		{
			UiType = UiType,
			TidTitle = TidTitle,
			EdTidTitle = EdTidTitle
		};
	}
}
