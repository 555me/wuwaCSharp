using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IHealthAttributeToTarget : IAttributeToTarget
{
	protected new Aki.TDConfigMgr.Quest.Fb.IHealthAttributeToTarget? FbInstance;

	protected new IHealthAttributeToTarget_SetValue? PocoInterface;

	public override EAttributeToTarget Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAttributeToTarget.Health;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float Min
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Min;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Min;
		}
		set
		{
			GetOrCreatePoco().Min = value;
		}
	}

	public virtual float Max
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Max;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Max;
		}
		set
		{
			GetOrCreatePoco().Max = value;
		}
	}

	public virtual bool? ZeroHealthOnDeath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ZeroHealthOnDeath;
			}
			return PocoInterface?.ZeroHealthOnDeath;
		}
		set
		{
			GetOrCreatePoco().ZeroHealthOnDeath = value;
		}
	}

	private IHealthAttributeToTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHealthAttributeToTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHealthAttributeToTarget_SetValue());
	}

	public static IHealthAttributeToTarget Create(Aki.TDConfigMgr.Quest.Fb.IHealthAttributeToTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHealthAttributeToTarget
		{
			FbInstance = instance
		};
	}

	public static IHealthAttributeToTarget CreateFromSetValue(IHealthAttributeToTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHealthAttributeToTarget
		{
			PocoInterface = value
		};
	}

	public new IHealthAttributeToTarget_SetValue ToSetValue()
	{
		return new IHealthAttributeToTarget_SetValue
		{
			Type = Type,
			Min = Min,
			Max = Max,
			ZeroHealthOnDeath = ZeroHealthOnDeath
		};
	}
}
