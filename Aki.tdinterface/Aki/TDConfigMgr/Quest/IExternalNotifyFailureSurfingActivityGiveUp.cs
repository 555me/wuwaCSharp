using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IExternalNotifyFailureSurfingActivityGiveUp : IExternalNotifyFailure
{
	protected new Aki.TDConfigMgr.Quest.Fb.IExternalNotifyFailureSurfingActivityGiveUp? FbInstance;

	protected new IExternalNotifyFailureSurfingActivityGiveUp_SetValue? PocoInterface;

	public override EExternalNotifyFailureType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExternalNotifyFailureType.SurfingActivityGiveUp;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IExternalNotifyFailureSurfingActivityGiveUp_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IExternalNotifyFailureSurfingActivityGiveUp_SetValue());
	}

	public static IExternalNotifyFailureSurfingActivityGiveUp Create(Aki.TDConfigMgr.Quest.Fb.IExternalNotifyFailureSurfingActivityGiveUp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExternalNotifyFailureSurfingActivityGiveUp
		{
			FbInstance = instance
		};
	}

	public static IExternalNotifyFailureSurfingActivityGiveUp CreateFromSetValue(IExternalNotifyFailureSurfingActivityGiveUp_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExternalNotifyFailureSurfingActivityGiveUp
		{
			PocoInterface = value
		};
	}

	public new IExternalNotifyFailureSurfingActivityGiveUp_SetValue ToSetValue()
	{
		return new IExternalNotifyFailureSurfingActivityGiveUp_SetValue
		{
			Type = Type
		};
	}
}
