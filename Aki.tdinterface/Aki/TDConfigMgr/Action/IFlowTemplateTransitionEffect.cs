using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowTemplateTransitionEffect
{
	protected Aki.TDConfigMgr.Action.Fb.IFlowTemplateTransitionEffect? FbInstance;

	protected IFlowTemplateTransitionEffect_SetValue? PocoInterface;

	public virtual EFlowTemplateTransitionEffectType Type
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

	private IFlowTemplateTransitionEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowTemplateTransitionEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowTemplateTransitionEffect_SetValue());
	}

	public static IFlowTemplateTransitionEffect Create(Aki.TDConfigMgr.Action.Fb.IFlowTemplateTransitionEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowTemplateTransitionEffect
		{
			FbInstance = instance
		};
	}

	public static IFlowTemplateTransitionEffect CreateFromSetValue(IFlowTemplateTransitionEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowTemplateTransitionEffect
		{
			PocoInterface = value
		};
	}

	public IFlowTemplateTransitionEffect_SetValue ToSetValue()
	{
		return new IFlowTemplateTransitionEffect_SetValue
		{
			Type = Type
		};
	}
}
