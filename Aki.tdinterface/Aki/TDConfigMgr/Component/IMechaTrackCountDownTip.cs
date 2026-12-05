using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMechaTrackCountDownTip : ITrampleTipType
{
	protected new Aki.TDConfigMgr.Component.Fb.IMechaTrackCountDownTip? FbInstance;

	protected new IMechaTrackCountDownTip_SetValue? PocoInterface;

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

	private IMechaTrackCountDownTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechaTrackCountDownTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechaTrackCountDownTip_SetValue());
	}

	public static IMechaTrackCountDownTip Create(Aki.TDConfigMgr.Component.Fb.IMechaTrackCountDownTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechaTrackCountDownTip
		{
			FbInstance = instance
		};
	}

	public static IMechaTrackCountDownTip CreateFromSetValue(IMechaTrackCountDownTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechaTrackCountDownTip
		{
			PocoInterface = value
		};
	}

	public new IMechaTrackCountDownTip_SetValue ToSetValue()
	{
		return new IMechaTrackCountDownTip_SetValue
		{
			Type = Type,
			TidCountDownTip = TidCountDownTip,
			EdTidCountDownTip = EdTidCountDownTip
		};
	}
}
