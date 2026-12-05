using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowTemplateBlurTransitionEffect : IFlowTemplateTransitionEffect
{
	protected new Aki.TDConfigMgr.Action.Fb.IFlowTemplateBlurTransitionEffect? FbInstance;

	protected new IFlowTemplateBlurTransitionEffect_SetValue? PocoInterface;

	public override EFlowTemplateTransitionEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFlowTemplateTransitionEffectType.Blur;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float Aperture
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Aperture;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Aperture;
		}
		set
		{
			GetOrCreatePoco().Aperture = value;
		}
	}

	public virtual float FadeInTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeInTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FadeInTime;
		}
		set
		{
			GetOrCreatePoco().FadeInTime = value;
		}
	}

	public virtual float FadeOutTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeOutTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FadeOutTime;
		}
		set
		{
			GetOrCreatePoco().FadeOutTime = value;
		}
	}

	private IFlowTemplateBlurTransitionEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowTemplateBlurTransitionEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowTemplateBlurTransitionEffect_SetValue());
	}

	public static IFlowTemplateBlurTransitionEffect Create(Aki.TDConfigMgr.Action.Fb.IFlowTemplateBlurTransitionEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowTemplateBlurTransitionEffect
		{
			FbInstance = instance
		};
	}

	public static IFlowTemplateBlurTransitionEffect CreateFromSetValue(IFlowTemplateBlurTransitionEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowTemplateBlurTransitionEffect
		{
			PocoInterface = value
		};
	}

	public new IFlowTemplateBlurTransitionEffect_SetValue ToSetValue()
	{
		return new IFlowTemplateBlurTransitionEffect_SetValue
		{
			Type = Type,
			Aperture = Aperture,
			FadeInTime = FadeInTime,
			FadeOutTime = FadeOutTime
		};
	}
}
