using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAnimalModelConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IAnimalModelConfig? FbInstance;

	protected IAnimalModelConfig_SetValue? PocoInterface;

	public virtual EAnimalModelType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAnimalModelType.Mesh;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAnimalModelConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAnimalModelConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAnimalModelConfig_SetValue());
	}

	public static IAnimalModelConfig Create(Aki.TDConfigMgr.Component.Fb.IAnimalModelConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAnimalModelConfig
		{
			FbInstance = instance
		};
	}

	public static IAnimalModelConfig CreateFromSetValue(IAnimalModelConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAnimalModelConfig
		{
			PocoInterface = value
		};
	}

	public IAnimalModelConfig_SetValue ToSetValue()
	{
		return new IAnimalModelConfig_SetValue
		{
			Type = Type
		};
	}
}
