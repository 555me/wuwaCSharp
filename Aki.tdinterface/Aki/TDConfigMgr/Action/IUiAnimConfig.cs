using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IUiAnimConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IUiAnimConfig? FbInstance;

	protected IUiAnimConfig_SetValue? PocoInterface;

	public virtual string? UiStartAnimName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiStartAnimName;
			}
			return PocoInterface?.UiStartAnimName;
		}
		set
		{
			GetOrCreatePoco().UiStartAnimName = value;
		}
	}

	public virtual string? UiEndAnimName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiEndAnimName;
			}
			return PocoInterface?.UiEndAnimName;
		}
		set
		{
			GetOrCreatePoco().UiEndAnimName = value;
		}
	}

	private IUiAnimConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUiAnimConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUiAnimConfig_SetValue());
	}

	public static IUiAnimConfig Create(Aki.TDConfigMgr.Action.Fb.IUiAnimConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUiAnimConfig
		{
			FbInstance = instance
		};
	}

	public static IUiAnimConfig CreateFromSetValue(IUiAnimConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUiAnimConfig
		{
			PocoInterface = value
		};
	}

	public IUiAnimConfig_SetValue ToSetValue()
	{
		return new IUiAnimConfig_SetValue
		{
			UiStartAnimName = UiStartAnimName,
			UiEndAnimName = UiEndAnimName
		};
	}
}
