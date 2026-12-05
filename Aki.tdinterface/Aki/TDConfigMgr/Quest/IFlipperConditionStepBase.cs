using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IFlipperConditionStepBase
{
	protected Aki.TDConfigMgr.Quest.Fb.IFlipperConditionStepBase? FbInstance;

	protected IFlipperConditionStepBase_SetValue? PocoInterface;

	public virtual EFlipperConditionStep Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFlipperConditionStep.Fight;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFlipperConditionStepBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlipperConditionStepBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlipperConditionStepBase_SetValue());
	}

	public static IFlipperConditionStepBase Create(Aki.TDConfigMgr.Quest.Fb.IFlipperConditionStepBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlipperConditionStepBase
		{
			FbInstance = instance
		};
	}

	public static IFlipperConditionStepBase CreateFromSetValue(IFlipperConditionStepBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlipperConditionStepBase
		{
			PocoInterface = value
		};
	}

	public IFlipperConditionStepBase_SetValue ToSetValue()
	{
		return new IFlipperConditionStepBase_SetValue
		{
			Type = Type
		};
	}
}
