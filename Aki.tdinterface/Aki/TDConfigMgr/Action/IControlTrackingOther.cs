using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IControlTrackingOther : IControlTrackingType
{
	protected new Aki.TDConfigMgr.Action.Fb.IControlTrackingOther? FbInstance;

	protected new IControlTrackingOther_SetValue? PocoInterface;

	public override EControlTrackingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EControlTrackingType.Self;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> Entities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Entities;
			}
			return PocoInterface?.Entities;
		}
		set
		{
			GetOrCreatePoco().Entities = value;
		}
	}

	private IControlTrackingOther_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IControlTrackingOther 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IControlTrackingOther_SetValue());
	}

	public static IControlTrackingOther Create(Aki.TDConfigMgr.Action.Fb.IControlTrackingOther? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IControlTrackingOther
		{
			FbInstance = instance
		};
	}

	public static IControlTrackingOther CreateFromSetValue(IControlTrackingOther_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IControlTrackingOther
		{
			PocoInterface = value
		};
	}

	public new IControlTrackingOther_SetValue ToSetValue()
	{
		return new IControlTrackingOther_SetValue
		{
			Type = Type,
			Entities = Entities
		};
	}
}
