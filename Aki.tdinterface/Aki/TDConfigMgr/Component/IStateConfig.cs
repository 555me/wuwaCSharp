using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStateConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IStateConfig? FbInstance;

	protected IStateConfig_SetValue? PocoInterface;

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	private IStateConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStateConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStateConfig_SetValue());
	}

	public static IStateConfig Create(Aki.TDConfigMgr.Component.Fb.IStateConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStateConfig
		{
			FbInstance = instance
		};
	}

	public static IStateConfig CreateFromSetValue(IStateConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStateConfig
		{
			PocoInterface = value
		};
	}

	public IStateConfig_SetValue ToSetValue()
	{
		return new IStateConfig_SetValue
		{
			State = State,
			Duration = Duration
		};
	}
}
