using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcModelConfig
{
	protected Aki.TDConfigMgr.Component.Fb.INpcModelConfig? FbInstance;

	protected INpcModelConfig_SetValue? PocoInterface;

	public virtual ENpcModelType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcModelType.Mesh;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private INpcModelConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcModelConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcModelConfig_SetValue());
	}

	public static INpcModelConfig Create(Aki.TDConfigMgr.Component.Fb.INpcModelConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcModelConfig
		{
			FbInstance = instance
		};
	}

	public static INpcModelConfig CreateFromSetValue(INpcModelConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcModelConfig
		{
			PocoInterface = value
		};
	}

	public INpcModelConfig_SetValue ToSetValue()
	{
		return new INpcModelConfig_SetValue
		{
			Type = Type
		};
	}
}
