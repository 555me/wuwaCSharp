using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class AiGearStrategyComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.AiGearStrategyComponent? FbInstance;

	protected new AiGearStrategyComponent_SetValue? PocoInterface;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual IAiGearStrategy StrategyType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StrategyType;
			}
			return PocoInterface?.StrategyType;
		}
		set
		{
			GetOrCreatePoco().StrategyType = value;
		}
	}

	private AiGearStrategyComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AiGearStrategyComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AiGearStrategyComponent_SetValue());
	}

	public static AiGearStrategyComponent Create(Aki.TDConfigMgr.Component.Fb.AiGearStrategyComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AiGearStrategyComponent
		{
			FbInstance = instance
		};
	}

	public static AiGearStrategyComponent CreateFromSetValue(AiGearStrategyComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AiGearStrategyComponent
		{
			PocoInterface = value
		};
	}

	public new AiGearStrategyComponent_SetValue ToSetValue()
	{
		return new AiGearStrategyComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			StrategyType = StrategyType
		};
	}
}
