using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISlopeSlidePerform : ISlidePerformType
{
	protected new Aki.TDConfigMgr.Component.Fb.ISlopeSlidePerform? FbInstance;

	protected new ISlopeSlidePerform_SetValue? PocoInterface;

	public override ESlidePerformType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESlidePerformType.SlopeSlide;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int? TriggerLandingDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerLandingDistance;
			}
			return PocoInterface?.TriggerLandingDistance;
		}
		set
		{
			GetOrCreatePoco().TriggerLandingDistance = value;
		}
	}

	public virtual int? FallbackLandingPointId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FallbackLandingPointId;
			}
			return PocoInterface?.FallbackLandingPointId;
		}
		set
		{
			GetOrCreatePoco().FallbackLandingPointId = value;
		}
	}

	public virtual bool? IsAllowJump
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAllowJump;
			}
			return PocoInterface?.IsAllowJump;
		}
		set
		{
			GetOrCreatePoco().IsAllowJump = value;
		}
	}

	private ISlopeSlidePerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISlopeSlidePerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISlopeSlidePerform_SetValue());
	}

	public static ISlopeSlidePerform Create(Aki.TDConfigMgr.Component.Fb.ISlopeSlidePerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISlopeSlidePerform
		{
			FbInstance = instance
		};
	}

	public static ISlopeSlidePerform CreateFromSetValue(ISlopeSlidePerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISlopeSlidePerform
		{
			PocoInterface = value
		};
	}

	public new ISlopeSlidePerform_SetValue ToSetValue()
	{
		return new ISlopeSlidePerform_SetValue
		{
			Type = Type,
			TriggerLandingDistance = TriggerLandingDistance,
			FallbackLandingPointId = FallbackLandingPointId,
			IsAllowJump = IsAllowJump
		};
	}
}
