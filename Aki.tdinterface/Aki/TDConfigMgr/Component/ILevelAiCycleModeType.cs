using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILevelAiCycleModeType
{
	protected Aki.TDConfigMgr.Component.Fb.ILevelAiCycleModeType? FbInstance;

	protected ILevelAiCycleModeType_SetValue? PocoInterface;

	public virtual ELevelAiCycleMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELevelAiCycleMode.Loop;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILevelAiCycleModeType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILevelAiCycleModeType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILevelAiCycleModeType_SetValue());
	}

	public static ILevelAiCycleModeType Create(Aki.TDConfigMgr.Component.Fb.ILevelAiCycleModeType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILevelAiCycleModeType
		{
			FbInstance = instance
		};
	}

	public static ILevelAiCycleModeType CreateFromSetValue(ILevelAiCycleModeType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILevelAiCycleModeType
		{
			PocoInterface = value
		};
	}

	public ILevelAiCycleModeType_SetValue ToSetValue()
	{
		return new ILevelAiCycleModeType_SetValue
		{
			Type = Type
		};
	}
}
