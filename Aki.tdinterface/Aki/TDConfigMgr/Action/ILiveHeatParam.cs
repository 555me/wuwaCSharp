using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveHeatParam : ILiveParamConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveHeatParam? FbInstance;

	protected new ILiveHeatParam_SetValue? PocoInterface;

	public override ELiveParamType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveParamType.Heat;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int MinHeat
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinHeat;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MinHeat;
		}
		set
		{
			GetOrCreatePoco().MinHeat = value;
		}
	}

	public virtual int MaxHeat
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxHeat;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxHeat;
		}
		set
		{
			GetOrCreatePoco().MaxHeat = value;
		}
	}

	private ILiveHeatParam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveHeatParam 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveHeatParam_SetValue());
	}

	public static ILiveHeatParam Create(Aki.TDConfigMgr.Action.Fb.ILiveHeatParam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveHeatParam
		{
			FbInstance = instance
		};
	}

	public static ILiveHeatParam CreateFromSetValue(ILiveHeatParam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveHeatParam
		{
			PocoInterface = value
		};
	}

	public new ILiveHeatParam_SetValue ToSetValue()
	{
		return new ILiveHeatParam_SetValue
		{
			Type = Type,
			MinHeat = MinHeat,
			MaxHeat = MaxHeat
		};
	}
}
