using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITriggerRangeStartCondition : ISpawnMonsterStartCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.ITriggerRangeStartCondition? FbInstance;

	protected new ITriggerRangeStartCondition_SetValue? PocoInterface;

	public override ESpawnMonsterStartCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpawnMonsterStartCondition.Immediate;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Range
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Range;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Range;
		}
		set
		{
			GetOrCreatePoco().Range = value;
		}
	}

	private ITriggerRangeStartCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITriggerRangeStartCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITriggerRangeStartCondition_SetValue());
	}

	public static ITriggerRangeStartCondition Create(Aki.TDConfigMgr.Component.Fb.ITriggerRangeStartCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITriggerRangeStartCondition
		{
			FbInstance = instance
		};
	}

	public static ITriggerRangeStartCondition CreateFromSetValue(ITriggerRangeStartCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITriggerRangeStartCondition
		{
			PocoInterface = value
		};
	}

	public new ITriggerRangeStartCondition_SetValue ToSetValue()
	{
		return new ITriggerRangeStartCondition_SetValue
		{
			Type = Type,
			Range = Range
		};
	}
}
