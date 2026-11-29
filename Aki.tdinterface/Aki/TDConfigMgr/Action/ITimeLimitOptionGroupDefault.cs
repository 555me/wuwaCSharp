using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITimeLimitOptionGroupDefault : ITimeLimitOptionGroupBaseStyle
{
	protected new Aki.TDConfigMgr.Action.Fb.ITimeLimitOptionGroupDefault? FbInstance;

	protected new ITimeLimitOptionGroupDefault_SetValue? PocoInterface;

	public override ETimeLimitOptionGroupStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETimeLimitOptionGroupStyle.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TimeoutOptionIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimeoutOptionIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TimeoutOptionIndex;
		}
		set
		{
			GetOrCreatePoco().TimeoutOptionIndex = value;
		}
	}

	public virtual float TimeLimit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimeLimit;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TimeLimit;
		}
		set
		{
			GetOrCreatePoco().TimeLimit = value;
		}
	}

	private ITimeLimitOptionGroupDefault_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimeLimitOptionGroupDefault 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimeLimitOptionGroupDefault_SetValue());
	}

	public static ITimeLimitOptionGroupDefault Create(Aki.TDConfigMgr.Action.Fb.ITimeLimitOptionGroupDefault? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimeLimitOptionGroupDefault
		{
			FbInstance = instance
		};
	}

	public static ITimeLimitOptionGroupDefault CreateFromSetValue(ITimeLimitOptionGroupDefault_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimeLimitOptionGroupDefault
		{
			PocoInterface = value
		};
	}

	public new ITimeLimitOptionGroupDefault_SetValue ToSetValue()
	{
		return new ITimeLimitOptionGroupDefault_SetValue
		{
			Type = Type,
			TimeoutOptionIndex = TimeoutOptionIndex,
			TimeLimit = TimeLimit
		};
	}
}
