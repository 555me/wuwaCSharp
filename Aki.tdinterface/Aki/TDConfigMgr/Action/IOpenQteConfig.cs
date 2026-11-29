using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOpenQteConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IOpenQteConfig? FbInstance;

	protected IOpenQteConfig_SetValue? PocoInterface;

	public virtual EOpenQteType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EOpenQteType.PanelQte;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IOpenQteConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOpenQteConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOpenQteConfig_SetValue());
	}

	public static IOpenQteConfig Create(Aki.TDConfigMgr.Action.Fb.IOpenQteConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOpenQteConfig
		{
			FbInstance = instance
		};
	}

	public static IOpenQteConfig CreateFromSetValue(IOpenQteConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOpenQteConfig
		{
			PocoInterface = value
		};
	}

	public IOpenQteConfig_SetValue ToSetValue()
	{
		return new IOpenQteConfig_SetValue
		{
			Type = Type
		};
	}
}
