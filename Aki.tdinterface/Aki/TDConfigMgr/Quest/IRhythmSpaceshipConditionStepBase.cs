using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRhythmSpaceshipConditionStepBase
{
	protected Aki.TDConfigMgr.Quest.Fb.IRhythmSpaceshipConditionStepBase? FbInstance;

	protected IRhythmSpaceshipConditionStepBase_SetValue? PocoInterface;

	public virtual ERhythmSpaceshipConditionStep Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERhythmSpaceshipConditionStep.Interact;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRhythmSpaceshipConditionStepBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRhythmSpaceshipConditionStepBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRhythmSpaceshipConditionStepBase_SetValue());
	}

	public static IRhythmSpaceshipConditionStepBase Create(Aki.TDConfigMgr.Quest.Fb.IRhythmSpaceshipConditionStepBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRhythmSpaceshipConditionStepBase
		{
			FbInstance = instance
		};
	}

	public static IRhythmSpaceshipConditionStepBase CreateFromSetValue(IRhythmSpaceshipConditionStepBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRhythmSpaceshipConditionStepBase
		{
			PocoInterface = value
		};
	}

	public IRhythmSpaceshipConditionStepBase_SetValue ToSetValue()
	{
		return new IRhythmSpaceshipConditionStepBase_SetValue
		{
			Type = Type
		};
	}
}
