using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrapDefenseConditionStepPreview : ITrapDefenseConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITrapDefenseConditionStepPreview? FbInstance;

	protected new ITrapDefenseConditionStepPreview_SetValue? PocoInterface;

	public override ETrapDefenseConditionStep Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETrapDefenseConditionStep.Reward;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITrapDefenseConditionStepPreview_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITrapDefenseConditionStepPreview_SetValue());
	}

	public static ITrapDefenseConditionStepPreview Create(Aki.TDConfigMgr.Quest.Fb.ITrapDefenseConditionStepPreview? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrapDefenseConditionStepPreview
		{
			FbInstance = instance
		};
	}

	public static ITrapDefenseConditionStepPreview CreateFromSetValue(ITrapDefenseConditionStepPreview_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrapDefenseConditionStepPreview
		{
			PocoInterface = value
		};
	}

	public new ITrapDefenseConditionStepPreview_SetValue ToSetValue()
	{
		return new ITrapDefenseConditionStepPreview_SetValue
		{
			Type = Type
		};
	}
}
