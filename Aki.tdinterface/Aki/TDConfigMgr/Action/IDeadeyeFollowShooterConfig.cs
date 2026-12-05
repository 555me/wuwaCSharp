using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDeadeyeFollowShooterConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IDeadeyeFollowShooterConfig? FbInstance;

	protected IDeadeyeFollowShooterConfig_SetValue? PocoInterface;

	public virtual string DeadeyeShooterDa
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DeadeyeShooterDa;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.DeadeyeShooterDa;
		}
		set
		{
			GetOrCreatePoco().DeadeyeShooterDa = value;
		}
	}

	private IDeadeyeFollowShooterConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDeadeyeFollowShooterConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDeadeyeFollowShooterConfig_SetValue());
	}

	public static IDeadeyeFollowShooterConfig Create(Aki.TDConfigMgr.Action.Fb.IDeadeyeFollowShooterConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDeadeyeFollowShooterConfig
		{
			FbInstance = instance
		};
	}

	public static IDeadeyeFollowShooterConfig CreateFromSetValue(IDeadeyeFollowShooterConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDeadeyeFollowShooterConfig
		{
			PocoInterface = value
		};
	}

	public IDeadeyeFollowShooterConfig_SetValue ToSetValue()
	{
		return new IDeadeyeFollowShooterConfig_SetValue
		{
			DeadeyeShooterDa = DeadeyeShooterDa
		};
	}
}
