using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INextSlideRail
{
	protected Aki.TDConfigMgr.Component.Fb.INextSlideRail? FbInstance;

	protected INextSlideRail_SetValue? PocoInterface;

	public virtual ETriggerKey TriggerKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerKey;
			}
			if (PocoInterface == null)
			{
				return ETriggerKey.Left;
			}
			return PocoInterface.TriggerKey;
		}
		set
		{
			GetOrCreatePoco().TriggerKey = value;
		}
	}

	public virtual int TargetRailEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetRailEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetRailEntityId;
		}
		set
		{
			GetOrCreatePoco().TargetRailEntityId = value;
		}
	}

	public virtual bool? IsFallbackRail
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFallbackRail;
			}
			return PocoInterface?.IsFallbackRail;
		}
		set
		{
			GetOrCreatePoco().IsFallbackRail = value;
		}
	}

	private INextSlideRail_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INextSlideRail 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INextSlideRail_SetValue());
	}

	public static INextSlideRail Create(Aki.TDConfigMgr.Component.Fb.INextSlideRail? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INextSlideRail
		{
			FbInstance = instance
		};
	}

	public static INextSlideRail CreateFromSetValue(INextSlideRail_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INextSlideRail
		{
			PocoInterface = value
		};
	}

	public INextSlideRail_SetValue ToSetValue()
	{
		return new INextSlideRail_SetValue
		{
			TriggerKey = TriggerKey,
			TargetRailEntityId = TargetRailEntityId,
			IsFallbackRail = IsFallbackRail
		};
	}
}
