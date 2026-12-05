using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AvgShakeUi : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AvgShakeUi? FbInstance;

	protected AvgShakeUi_SetValue? PocoInterface;

	public virtual EAvgShakeUiIntensity Intensity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Intensity;
			}
			if (PocoInterface == null)
			{
				return EAvgShakeUiIntensity.Weak;
			}
			return PocoInterface.Intensity;
		}
		set
		{
			GetOrCreatePoco().Intensity = value;
		}
	}

	public virtual int RepeatCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RepeatCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RepeatCount;
		}
		set
		{
			GetOrCreatePoco().RepeatCount = value;
		}
	}

	private AvgShakeUi_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AvgShakeUi 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AvgShakeUi_SetValue());
	}

	public static AvgShakeUi Create(Aki.TDConfigMgr.Action.Fb.AvgShakeUi? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AvgShakeUi
		{
			FbInstance = instance
		};
	}

	public static AvgShakeUi CreateFromSetValue(AvgShakeUi_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AvgShakeUi
		{
			PocoInterface = value
		};
	}

	public AvgShakeUi_SetValue ToSetValue()
	{
		return new AvgShakeUi_SetValue
		{
			Intensity = Intensity,
			RepeatCount = RepeatCount
		};
	}
}
