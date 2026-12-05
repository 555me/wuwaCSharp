using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DollGrabItemDelivery : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DollGrabItemDelivery? FbInstance;

	protected DollGrabItemDelivery_SetValue? PocoInterface;

	public virtual int ShowcaseId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowcaseId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ShowcaseId;
		}
		set
		{
			GetOrCreatePoco().ShowcaseId = value;
		}
	}

	private DollGrabItemDelivery_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DollGrabItemDelivery 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DollGrabItemDelivery_SetValue());
	}

	public static DollGrabItemDelivery Create(Aki.TDConfigMgr.Action.Fb.DollGrabItemDelivery? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DollGrabItemDelivery
		{
			FbInstance = instance
		};
	}

	public static DollGrabItemDelivery CreateFromSetValue(DollGrabItemDelivery_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DollGrabItemDelivery
		{
			PocoInterface = value
		};
	}

	public DollGrabItemDelivery_SetValue ToSetValue()
	{
		return new DollGrabItemDelivery_SetValue
		{
			ShowcaseId = ShowcaseId
		};
	}
}
