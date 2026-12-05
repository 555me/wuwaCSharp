using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IFlipperConditionStepFight : IFlipperConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IFlipperConditionStepFight? FbInstance;

	protected new IFlipperConditionStepFight_SetValue? PocoInterface;

	public override EFlipperConditionStep Type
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

	private IFlipperConditionStepFight_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlipperConditionStepFight 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlipperConditionStepFight_SetValue());
	}

	public static IFlipperConditionStepFight Create(Aki.TDConfigMgr.Quest.Fb.IFlipperConditionStepFight? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlipperConditionStepFight
		{
			FbInstance = instance
		};
	}

	public static IFlipperConditionStepFight CreateFromSetValue(IFlipperConditionStepFight_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlipperConditionStepFight
		{
			PocoInterface = value
		};
	}

	public new IFlipperConditionStepFight_SetValue ToSetValue()
	{
		return new IFlipperConditionStepFight_SetValue
		{
			Type = Type
		};
	}
}
