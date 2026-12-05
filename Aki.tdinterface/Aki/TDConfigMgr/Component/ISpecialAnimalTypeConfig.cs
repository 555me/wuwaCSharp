using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISpecialAnimalTypeConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ISpecialAnimalTypeConfig? FbInstance;

	protected ISpecialAnimalTypeConfig_SetValue? PocoInterface;

	public virtual ESpecialAnimalType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpecialAnimalType.CollectAnimal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISpecialAnimalTypeConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpecialAnimalTypeConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpecialAnimalTypeConfig_SetValue());
	}

	public static ISpecialAnimalTypeConfig Create(Aki.TDConfigMgr.Component.Fb.ISpecialAnimalTypeConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpecialAnimalTypeConfig
		{
			FbInstance = instance
		};
	}

	public static ISpecialAnimalTypeConfig CreateFromSetValue(ISpecialAnimalTypeConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpecialAnimalTypeConfig
		{
			PocoInterface = value
		};
	}

	public ISpecialAnimalTypeConfig_SetValue ToSetValue()
	{
		return new ISpecialAnimalTypeConfig_SetValue
		{
			Type = Type
		};
	}
}
