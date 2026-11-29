using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IConnectorPathAdvanceVisual
{
	protected Aki.TDConfigMgr.Component.Fb.IConnectorPathAdvanceVisual? FbInstance;

	protected IConnectorPathAdvanceVisual_SetValue? PocoInterface;

	public virtual EConnectorPathAdvanceVisualType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EConnectorPathAdvanceVisualType.VasePlant;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IConnectorPathAdvanceVisual_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IConnectorPathAdvanceVisual 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IConnectorPathAdvanceVisual_SetValue());
	}

	public static IConnectorPathAdvanceVisual Create(Aki.TDConfigMgr.Component.Fb.IConnectorPathAdvanceVisual? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IConnectorPathAdvanceVisual
		{
			FbInstance = instance
		};
	}

	public static IConnectorPathAdvanceVisual CreateFromSetValue(IConnectorPathAdvanceVisual_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IConnectorPathAdvanceVisual
		{
			PocoInterface = value
		};
	}

	public IConnectorPathAdvanceVisual_SetValue ToSetValue()
	{
		return new IConnectorPathAdvanceVisual_SetValue
		{
			Type = Type
		};
	}
}
