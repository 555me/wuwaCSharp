using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRenderTrajectoryConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IRenderTrajectoryConfig? FbInstance;

	protected IRenderTrajectoryConfig_SetValue? PocoInterface;

	public virtual float Time
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Time;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Time;
		}
		set
		{
			GetOrCreatePoco().Time = value;
		}
	}

	public virtual string Effect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Effect;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Effect;
		}
		set
		{
			GetOrCreatePoco().Effect = value;
		}
	}

	private IRenderTrajectoryConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRenderTrajectoryConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRenderTrajectoryConfig_SetValue());
	}

	public static IRenderTrajectoryConfig Create(Aki.TDConfigMgr.Component.Fb.IRenderTrajectoryConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRenderTrajectoryConfig
		{
			FbInstance = instance
		};
	}

	public static IRenderTrajectoryConfig CreateFromSetValue(IRenderTrajectoryConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRenderTrajectoryConfig
		{
			PocoInterface = value
		};
	}

	public IRenderTrajectoryConfig_SetValue ToSetValue()
	{
		return new IRenderTrajectoryConfig_SetValue
		{
			Time = Time,
			Effect = Effect
		};
	}
}
