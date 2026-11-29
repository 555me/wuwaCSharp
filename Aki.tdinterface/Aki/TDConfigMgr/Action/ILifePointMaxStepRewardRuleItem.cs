using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILifePointMaxStepRewardRuleItem
{
	protected Aki.TDConfigMgr.Action.Fb.ILifePointMaxStepRewardRuleItem? FbInstance;

	protected ILifePointMaxStepRewardRuleItem_SetValue? PocoInterface;

	public virtual int PaintCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PaintCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PaintCount;
		}
		set
		{
			GetOrCreatePoco().PaintCount = value;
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

	private ILifePointMaxStepRewardRuleItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILifePointMaxStepRewardRuleItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILifePointMaxStepRewardRuleItem_SetValue());
	}

	public static ILifePointMaxStepRewardRuleItem Create(Aki.TDConfigMgr.Action.Fb.ILifePointMaxStepRewardRuleItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILifePointMaxStepRewardRuleItem
		{
			FbInstance = instance
		};
	}

	public static ILifePointMaxStepRewardRuleItem CreateFromSetValue(ILifePointMaxStepRewardRuleItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILifePointMaxStepRewardRuleItem
		{
			PocoInterface = value
		};
	}

	public ILifePointMaxStepRewardRuleItem_SetValue ToSetValue()
	{
		return new ILifePointMaxStepRewardRuleItem_SetValue
		{
			PaintCount = PaintCount,
			AddStep = AddStep
		};
	}
}
