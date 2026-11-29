using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractType
{
	protected Aki.TDConfigMgr.Component.Fb.INpcUiInteractType? FbInstance;

	protected INpcUiInteractType_SetValue? PocoInterface;

	public virtual ENpcUiInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcUiInteractType.HandInItem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private INpcUiInteractType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcUiInteractType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcUiInteractType_SetValue());
	}

	public static INpcUiInteractType Create(Aki.TDConfigMgr.Component.Fb.INpcUiInteractType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcUiInteractType
		{
			FbInstance = instance
		};
	}

	public static INpcUiInteractType CreateFromSetValue(INpcUiInteractType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcUiInteractType
		{
			PocoInterface = value
		};
	}

	public INpcUiInteractType_SetValue ToSetValue()
	{
		return new INpcUiInteractType_SetValue
		{
			Type = Type
		};
	}
}
