using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICycleModeType
{
	protected Aki.TDConfigMgr.Component.Fb.ICycleModeType? FbInstance;

	protected ICycleModeType_SetValue? PocoInterface;

	public virtual EPatrolCycleMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPatrolCycleMode.Loop;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICycleModeType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICycleModeType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICycleModeType_SetValue());
	}

	public static ICycleModeType Create(Aki.TDConfigMgr.Component.Fb.ICycleModeType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICycleModeType
		{
			FbInstance = instance
		};
	}

	public static ICycleModeType CreateFromSetValue(ICycleModeType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICycleModeType
		{
			PocoInterface = value
		};
	}

	public ICycleModeType_SetValue ToSetValue()
	{
		return new ICycleModeType_SetValue
		{
			Type = Type
		};
	}
}
