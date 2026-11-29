using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFanInteractType
{
	protected Aki.TDConfigMgr.Component.Fb.IFanInteractType? FbInstance;

	protected IFanInteractType_SetValue? PocoInterface;

	public virtual EFanInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFanInteractType.Hit;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFanInteractType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFanInteractType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFanInteractType_SetValue());
	}

	public static IFanInteractType Create(Aki.TDConfigMgr.Component.Fb.IFanInteractType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFanInteractType
		{
			FbInstance = instance
		};
	}

	public static IFanInteractType CreateFromSetValue(IFanInteractType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFanInteractType
		{
			PocoInterface = value
		};
	}

	public IFanInteractType_SetValue ToSetValue()
	{
		return new IFanInteractType_SetValue
		{
			Type = Type
		};
	}
}
