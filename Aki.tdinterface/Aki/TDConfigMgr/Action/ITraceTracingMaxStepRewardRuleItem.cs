using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITraceTracingMaxStepRewardRuleItem
{
	protected Aki.TDConfigMgr.Action.Fb.ITraceTracingMaxStepRewardRuleItem? FbInstance;

	protected ITraceTracingMaxStepRewardRuleItem_SetValue? PocoInterface;

	public virtual int RestartCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RestartCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RestartCount;
		}
		set
		{
			GetOrCreatePoco().RestartCount = value;
		}
	}

	public virtual int AddStep
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AddStep;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AddStep;
		}
		set
		{
			GetOrCreatePoco().AddStep = value;
		}
	}

	private ITraceTracingMaxStepRewardRuleItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITraceTracingMaxStepRewardRuleItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITraceTracingMaxStepRewardRuleItem_SetValue());
	}

	public static ITraceTracingMaxStepRewardRuleItem Create(Aki.TDConfigMgr.Action.Fb.ITraceTracingMaxStepRewardRuleItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITraceTracingMaxStepRewardRuleItem
		{
			FbInstance = instance
		};
	}

	public static ITraceTracingMaxStepRewardRuleItem CreateFromSetValue(ITraceTracingMaxStepRewardRuleItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITraceTracingMaxStepRewardRuleItem
		{
			PocoInterface = value
		};
	}

	public ITraceTracingMaxStepRewardRuleItem_SetValue ToSetValue()
	{
		return new ITraceTracingMaxStepRewardRuleItem_SetValue
		{
			RestartCount = RestartCount,
			AddStep = AddStep
		};
	}
}
