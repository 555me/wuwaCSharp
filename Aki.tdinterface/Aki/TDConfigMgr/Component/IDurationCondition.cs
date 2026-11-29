using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDurationCondition : ISpawnMonsterCompleteCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IDurationCondition? FbInstance;

	protected new IDurationCondition_SetValue? PocoInterface;

	public override ESpawnMonsterCompleteCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpawnMonsterCompleteCondition.AllKill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	public virtual bool? Refill
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Refill;
			}
			return PocoInterface?.Refill;
		}
		set
		{
			GetOrCreatePoco().Refill = value;
		}
	}

	private IDurationCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDurationCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDurationCondition_SetValue());
	}

	public static IDurationCondition Create(Aki.TDConfigMgr.Component.Fb.IDurationCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDurationCondition
		{
			FbInstance = instance
		};
	}

	public static IDurationCondition CreateFromSetValue(IDurationCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDurationCondition
		{
			PocoInterface = value
		};
	}

	public new IDurationCondition_SetValue ToSetValue()
	{
		return new IDurationCondition_SetValue
		{
			Type = Type,
			Duration = Duration,
			Refill = Refill
		};
	}
}
