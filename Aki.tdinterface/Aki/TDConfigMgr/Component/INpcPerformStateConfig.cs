using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcPerformStateConfig
{
	protected Aki.TDConfigMgr.Component.Fb.INpcPerformStateConfig? FbInstance;

	protected INpcPerformStateConfig_SetValue? PocoInterface;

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

	public virtual string? MaterialDa
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaterialDa;
			}
			return PocoInterface?.MaterialDa;
		}
		set
		{
			GetOrCreatePoco().MaterialDa = value;
		}
	}

	public virtual List<int>? BuffEffectIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BuffEffectIds;
			}
			return PocoInterface?.BuffEffectIds;
		}
		set
		{
			GetOrCreatePoco().BuffEffectIds = value;
		}
	}

	private INpcPerformStateConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcPerformStateConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcPerformStateConfig_SetValue());
	}

	public static INpcPerformStateConfig Create(Aki.TDConfigMgr.Component.Fb.INpcPerformStateConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcPerformStateConfig
		{
			FbInstance = instance
		};
	}

	public static INpcPerformStateConfig CreateFromSetValue(INpcPerformStateConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcPerformStateConfig
		{
			PocoInterface = value
		};
	}

	public INpcPerformStateConfig_SetValue ToSetValue()
	{
		return new INpcPerformStateConfig_SetValue
		{
			State = State,
			MaterialDa = MaterialDa,
			BuffEffectIds = BuffEffectIds
		};
	}
}
