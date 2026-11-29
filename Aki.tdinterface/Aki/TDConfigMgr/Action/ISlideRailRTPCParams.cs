using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISlideRailRTPCParams
{
	protected Aki.TDConfigMgr.Action.Fb.ISlideRailRTPCParams? FbInstance;

	protected ISlideRailRTPCParams_SetValue? PocoInterface;

	public virtual string RTPCName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RTPCName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.RTPCName;
		}
		set
		{
			GetOrCreatePoco().RTPCName = value;
		}
	}

	private ISlideRailRTPCParams_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISlideRailRTPCParams 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISlideRailRTPCParams_SetValue());
	}

	public static ISlideRailRTPCParams Create(Aki.TDConfigMgr.Action.Fb.ISlideRailRTPCParams? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISlideRailRTPCParams
		{
			FbInstance = instance
		};
	}

	public static ISlideRailRTPCParams CreateFromSetValue(ISlideRailRTPCParams_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISlideRailRTPCParams
		{
			PocoInterface = value
		};
	}

	public ISlideRailRTPCParams_SetValue ToSetValue()
	{
		return new ISlideRailRTPCParams_SetValue
		{
			RTPCName = RTPCName
		};
	}
}
