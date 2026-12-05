using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRhythmSpaceshipConditionStepInteract : IRhythmSpaceshipConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRhythmSpaceshipConditionStepInteract? FbInstance;

	protected new IRhythmSpaceshipConditionStepInteract_SetValue? PocoInterface;

	public override ERhythmSpaceshipConditionStep Type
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

	private IRhythmSpaceshipConditionStepInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRhythmSpaceshipConditionStepInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRhythmSpaceshipConditionStepInteract_SetValue());
	}

	public static IRhythmSpaceshipConditionStepInteract Create(Aki.TDConfigMgr.Quest.Fb.IRhythmSpaceshipConditionStepInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRhythmSpaceshipConditionStepInteract
		{
			FbInstance = instance
		};
	}

	public static IRhythmSpaceshipConditionStepInteract CreateFromSetValue(IRhythmSpaceshipConditionStepInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRhythmSpaceshipConditionStepInteract
		{
			PocoInterface = value
		};
	}

	public new IRhythmSpaceshipConditionStepInteract_SetValue ToSetValue()
	{
		return new IRhythmSpaceshipConditionStepInteract_SetValue
		{
			Type = Type
		};
	}
}
