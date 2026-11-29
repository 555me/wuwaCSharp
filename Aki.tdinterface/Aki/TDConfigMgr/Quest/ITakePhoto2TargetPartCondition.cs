using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2TargetPartCondition
{
	protected Aki.TDConfigMgr.Quest.Fb.ITakePhoto2TargetPartCondition? FbInstance;

	protected ITakePhoto2TargetPartCondition_SetValue? PocoInterface;

	public virtual List<string> Tags
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Tags;
			}
			return PocoInterface?.Tags;
		}
		set
		{
			GetOrCreatePoco().Tags = value;
		}
	}

	private ITakePhoto2TargetPartCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2TargetPartCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2TargetPartCondition_SetValue());
	}

	public static ITakePhoto2TargetPartCondition Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2TargetPartCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2TargetPartCondition
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2TargetPartCondition CreateFromSetValue(ITakePhoto2TargetPartCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2TargetPartCondition
		{
			PocoInterface = value
		};
	}

	public ITakePhoto2TargetPartCondition_SetValue ToSetValue()
	{
		return new ITakePhoto2TargetPartCondition_SetValue
		{
			Tags = Tags
		};
	}
}
