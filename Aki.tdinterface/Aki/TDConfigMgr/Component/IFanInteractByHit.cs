using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFanInteractByHit : IFanInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IFanInteractByHit? FbInstance;

	protected new IFanInteractByHit_SetValue? PocoInterface;

	public override EFanInteractType Type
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

	private IFanInteractByHit_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFanInteractByHit 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFanInteractByHit_SetValue());
	}

	public static IFanInteractByHit Create(Aki.TDConfigMgr.Component.Fb.IFanInteractByHit? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFanInteractByHit
		{
			FbInstance = instance
		};
	}

	public static IFanInteractByHit CreateFromSetValue(IFanInteractByHit_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFanInteractByHit
		{
			PocoInterface = value
		};
	}

	public new IFanInteractByHit_SetValue ToSetValue()
	{
		return new IFanInteractByHit_SetValue
		{
			Type = Type
		};
	}
}
