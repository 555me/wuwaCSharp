using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISeasonLoopConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ISeasonLoopConfig? FbInstance;

	protected ISeasonLoopConfig_SetValue? PocoInterface;

	public virtual float HoldTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HoldTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.HoldTime;
		}
		set
		{
			GetOrCreatePoco().HoldTime = value;
		}
	}

	public virtual float SwitchTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SwitchTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.SwitchTime;
		}
		set
		{
			GetOrCreatePoco().SwitchTime = value;
		}
	}

	private ISeasonLoopConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISeasonLoopConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISeasonLoopConfig_SetValue());
	}

	public static ISeasonLoopConfig Create(Aki.TDConfigMgr.Action.Fb.ISeasonLoopConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISeasonLoopConfig
		{
			FbInstance = instance
		};
	}

	public static ISeasonLoopConfig CreateFromSetValue(ISeasonLoopConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISeasonLoopConfig
		{
			PocoInterface = value
		};
	}

	public ISeasonLoopConfig_SetValue ToSetValue()
	{
		return new ISeasonLoopConfig_SetValue
		{
			HoldTime = HoldTime,
			SwitchTime = SwitchTime
		};
	}
}
