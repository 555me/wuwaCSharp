using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IModifyMaterialConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IModifyMaterialConfig? FbInstance;

	protected IModifyMaterialConfig_SetValue? PocoInterface;

	public virtual EModifyActorMaterialType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EModifyActorMaterialType.ChangeMaterialData;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IModifyMaterialConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IModifyMaterialConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IModifyMaterialConfig_SetValue());
	}

	public static IModifyMaterialConfig Create(Aki.TDConfigMgr.Action.Fb.IModifyMaterialConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IModifyMaterialConfig
		{
			FbInstance = instance
		};
	}

	public static IModifyMaterialConfig CreateFromSetValue(IModifyMaterialConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IModifyMaterialConfig
		{
			PocoInterface = value
		};
	}

	public IModifyMaterialConfig_SetValue ToSetValue()
	{
		return new IModifyMaterialConfig_SetValue
		{
			Type = Type
		};
	}
}
