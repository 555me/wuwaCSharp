using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICountDownTextTip : ITrampleTipType
{
	protected new Aki.TDConfigMgr.Component.Fb.ICountDownTextTip? FbInstance;

	protected new ICountDownTextTip_SetValue? PocoInterface;

	public override ETrampleTipType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETrampleTipType.CountDownTextTip;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string TidCountDownTip
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidCountDownTip;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidCountDownTip;
		}
		set
		{
			GetOrCreatePoco().TidCountDownTip = value;
		}
	}

	public virtual string? EdTidCountDownTip
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidCountDownTip;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidCountDownTip = value;
		}
	}

	private ICountDownTextTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICountDownTextTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICountDownTextTip_SetValue());
	}

	public static ICountDownTextTip Create(Aki.TDConfigMgr.Component.Fb.ICountDownTextTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICountDownTextTip
		{
			FbInstance = instance
		};
	}

	public static ICountDownTextTip CreateFromSetValue(ICountDownTextTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICountDownTextTip
		{
			PocoInterface = value
		};
	}

	public new ICountDownTextTip_SetValue ToSetValue()
	{
		return new ICountDownTextTip_SetValue
		{
			Type = Type,
			TidCountDownTip = TidCountDownTip,
			EdTidCountDownTip = EdTidCountDownTip
		};
	}
}
