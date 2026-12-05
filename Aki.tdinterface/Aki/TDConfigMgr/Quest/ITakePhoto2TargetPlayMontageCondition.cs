using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2TargetPlayMontageCondition
{
	protected Aki.TDConfigMgr.Quest.Fb.ITakePhoto2TargetPlayMontageCondition? FbInstance;

	protected ITakePhoto2TargetPlayMontageCondition_SetValue? PocoInterface;

	public virtual string MontagePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MontagePath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MontagePath;
		}
		set
		{
			GetOrCreatePoco().MontagePath = value;
		}
	}

	private ITakePhoto2TargetPlayMontageCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2TargetPlayMontageCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2TargetPlayMontageCondition_SetValue());
	}

	public static ITakePhoto2TargetPlayMontageCondition Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2TargetPlayMontageCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2TargetPlayMontageCondition
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2TargetPlayMontageCondition CreateFromSetValue(ITakePhoto2TargetPlayMontageCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2TargetPlayMontageCondition
		{
			PocoInterface = value
		};
	}

	public ITakePhoto2TargetPlayMontageCondition_SetValue ToSetValue()
	{
		return new ITakePhoto2TargetPlayMontageCondition_SetValue
		{
			MontagePath = MontagePath
		};
	}
}
