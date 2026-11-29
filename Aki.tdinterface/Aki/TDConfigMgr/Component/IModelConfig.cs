using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IModelConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IModelConfig? FbInstance;

	protected IModelConfig_SetValue? PocoInterface;

	public virtual EModelType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EModelType.LevelPrefab;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IModelConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IModelConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IModelConfig_SetValue());
	}

	public static IModelConfig Create(Aki.TDConfigMgr.Component.Fb.IModelConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IModelConfig
		{
			FbInstance = instance
		};
	}

	public static IModelConfig CreateFromSetValue(IModelConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IModelConfig
		{
			PocoInterface = value
		};
	}

	public IModelConfig_SetValue ToSetValue()
	{
		return new IModelConfig_SetValue
		{
			Type = Type
		};
	}
}
