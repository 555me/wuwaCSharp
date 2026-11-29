using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class FlowDefineNpcGroupPerform : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FlowDefineNpcGroupPerform? FbInstance;

	protected FlowDefineNpcGroupPerform_SetValue? PocoInterface;

	public virtual IFlowDefineNpcGroupPerformType PerformType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerformType;
			}
			return PocoInterface?.PerformType;
		}
		set
		{
			GetOrCreatePoco().PerformType = value;
		}
	}

	private FlowDefineNpcGroupPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FlowDefineNpcGroupPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FlowDefineNpcGroupPerform_SetValue());
	}

	public static FlowDefineNpcGroupPerform Create(Aki.TDConfigMgr.Action.Fb.FlowDefineNpcGroupPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FlowDefineNpcGroupPerform
		{
			FbInstance = instance
		};
	}

	public static FlowDefineNpcGroupPerform CreateFromSetValue(FlowDefineNpcGroupPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FlowDefineNpcGroupPerform
		{
			PocoInterface = value
		};
	}

	public FlowDefineNpcGroupPerform_SetValue ToSetValue()
	{
		return new FlowDefineNpcGroupPerform_SetValue
		{
			PerformType = PerformType
		};
	}
}
