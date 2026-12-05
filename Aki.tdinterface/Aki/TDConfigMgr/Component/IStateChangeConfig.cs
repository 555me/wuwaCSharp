using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStateChangeConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IStateChangeConfig? FbInstance;

	protected IStateChangeConfig_SetValue? PocoInterface;

	public virtual string? RefreshState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RefreshState;
			}
			return PocoInterface?.RefreshState;
		}
		set
		{
			GetOrCreatePoco().RefreshState = value;
		}
	}

	public virtual string? SubDestroyState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SubDestroyState;
			}
			return PocoInterface?.SubDestroyState;
		}
		set
		{
			GetOrCreatePoco().SubDestroyState = value;
		}
	}

	private IStateChangeConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStateChangeConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStateChangeConfig_SetValue());
	}

	public static IStateChangeConfig Create(Aki.TDConfigMgr.Component.Fb.IStateChangeConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStateChangeConfig
		{
			FbInstance = instance
		};
	}

	public static IStateChangeConfig CreateFromSetValue(IStateChangeConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStateChangeConfig
		{
			PocoInterface = value
		};
	}

	public IStateChangeConfig_SetValue ToSetValue()
	{
		return new IStateChangeConfig_SetValue
		{
			RefreshState = RefreshState,
			SubDestroyState = SubDestroyState
		};
	}
}
