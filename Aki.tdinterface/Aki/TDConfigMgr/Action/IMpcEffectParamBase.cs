using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMpcEffectParamBase
{
	protected Aki.TDConfigMgr.Action.Fb.IMpcEffectParamBase? FbInstance;

	protected IMpcEffectParamBase_SetValue? PocoInterface;

	public virtual EMpcEffectParamType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMpcEffectParamType.PostProcessVolumeCenterPosition;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMpcEffectParamBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMpcEffectParamBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMpcEffectParamBase_SetValue());
	}

	public static IMpcEffectParamBase Create(Aki.TDConfigMgr.Action.Fb.IMpcEffectParamBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMpcEffectParamBase
		{
			FbInstance = instance
		};
	}

	public static IMpcEffectParamBase CreateFromSetValue(IMpcEffectParamBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMpcEffectParamBase
		{
			PocoInterface = value
		};
	}

	public IMpcEffectParamBase_SetValue ToSetValue()
	{
		return new IMpcEffectParamBase_SetValue
		{
			Type = Type
		};
	}
}
