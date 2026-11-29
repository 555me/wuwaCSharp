using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITimeLimitOptionGroupBaseStyle
{
	protected Aki.TDConfigMgr.Action.Fb.ITimeLimitOptionGroupBaseStyle? FbInstance;

	protected ITimeLimitOptionGroupBaseStyle_SetValue? PocoInterface;

	public virtual ETimeLimitOptionGroupStyle Type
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

	private ITimeLimitOptionGroupBaseStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimeLimitOptionGroupBaseStyle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimeLimitOptionGroupBaseStyle_SetValue());
	}

	public static ITimeLimitOptionGroupBaseStyle Create(Aki.TDConfigMgr.Action.Fb.ITimeLimitOptionGroupBaseStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimeLimitOptionGroupBaseStyle
		{
			FbInstance = instance
		};
	}

	public static ITimeLimitOptionGroupBaseStyle CreateFromSetValue(ITimeLimitOptionGroupBaseStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimeLimitOptionGroupBaseStyle
		{
			PocoInterface = value
		};
	}

	public ITimeLimitOptionGroupBaseStyle_SetValue ToSetValue()
	{
		return new ITimeLimitOptionGroupBaseStyle_SetValue
		{
			Type = Type
		};
	}
}
