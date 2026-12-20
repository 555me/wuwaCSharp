using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IExternalNotifyFailure
{
	protected Aki.TDConfigMgr.Quest.Fb.IExternalNotifyFailure? FbInstance;

	protected IExternalNotifyFailure_SetValue? PocoInterface;

	public virtual EExternalNotifyFailureType Type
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

	private IExternalNotifyFailure_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IExternalNotifyFailure_SetValue());
	}

	public static IExternalNotifyFailure Create(Aki.TDConfigMgr.Quest.Fb.IExternalNotifyFailure? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExternalNotifyFailure
		{
			FbInstance = instance
		};
	}

	public static IExternalNotifyFailure CreateFromSetValue(IExternalNotifyFailure_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExternalNotifyFailure
		{
			PocoInterface = value
		};
	}

	public IExternalNotifyFailure_SetValue ToSetValue()
	{
		return new IExternalNotifyFailure_SetValue
		{
			Type = Type
		};
	}
}
