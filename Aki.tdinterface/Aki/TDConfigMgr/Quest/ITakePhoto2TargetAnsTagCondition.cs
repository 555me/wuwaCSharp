using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2TargetAnsTagCondition
{
	protected Aki.TDConfigMgr.Quest.Fb.ITakePhoto2TargetAnsTagCondition? FbInstance;

	protected ITakePhoto2TargetAnsTagCondition_SetValue? PocoInterface;

	public virtual string MontageTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MontageTag;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MontageTag;
		}
		set
		{
			GetOrCreatePoco().MontageTag = value;
		}
	}

	private ITakePhoto2TargetAnsTagCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2TargetAnsTagCondition_SetValue());
	}

	public static ITakePhoto2TargetAnsTagCondition Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2TargetAnsTagCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2TargetAnsTagCondition
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2TargetAnsTagCondition CreateFromSetValue(ITakePhoto2TargetAnsTagCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2TargetAnsTagCondition
		{
			PocoInterface = value
		};
	}

	public ITakePhoto2TargetAnsTagCondition_SetValue ToSetValue()
	{
		return new ITakePhoto2TargetAnsTagCondition_SetValue
		{
			MontageTag = MontageTag
		};
	}
}
