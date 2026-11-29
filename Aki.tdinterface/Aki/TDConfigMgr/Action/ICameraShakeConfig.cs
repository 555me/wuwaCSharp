using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICameraShakeConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ICameraShakeConfig? FbInstance;

	protected ICameraShakeConfig_SetValue? PocoInterface;

	public virtual ECameraShakeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECameraShakeType.Constant;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICameraShakeConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICameraShakeConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICameraShakeConfig_SetValue());
	}

	public static ICameraShakeConfig Create(Aki.TDConfigMgr.Action.Fb.ICameraShakeConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraShakeConfig
		{
			FbInstance = instance
		};
	}

	public static ICameraShakeConfig CreateFromSetValue(ICameraShakeConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraShakeConfig
		{
			PocoInterface = value
		};
	}

	public ICameraShakeConfig_SetValue ToSetValue()
	{
		return new ICameraShakeConfig_SetValue
		{
			Type = Type
		};
	}
}
