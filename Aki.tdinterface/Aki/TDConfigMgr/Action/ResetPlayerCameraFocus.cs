using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ResetPlayerCameraFocus : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ResetPlayerCameraFocus? FbInstance;

	protected ResetPlayerCameraFocus_SetValue? PocoInterface;

	public virtual IResetPlayerFocusType ResetType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ResetType;
			}
			return PocoInterface?.ResetType;
		}
		set
		{
			GetOrCreatePoco().ResetType = value;
		}
	}

	public virtual float FadeInTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeInTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FadeInTime;
		}
		set
		{
			GetOrCreatePoco().FadeInTime = value;
		}
	}

	public virtual bool? CannotInterrupt
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CannotInterrupt;
			}
			return PocoInterface?.CannotInterrupt;
		}
		set
		{
			GetOrCreatePoco().CannotInterrupt = value;
		}
	}

	public virtual float? Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			return PocoInterface?.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	private ResetPlayerCameraFocus_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ResetPlayerCameraFocus 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ResetPlayerCameraFocus_SetValue());
	}

	public static ResetPlayerCameraFocus Create(Aki.TDConfigMgr.Action.Fb.ResetPlayerCameraFocus? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ResetPlayerCameraFocus
		{
			FbInstance = instance
		};
	}

	public static ResetPlayerCameraFocus CreateFromSetValue(ResetPlayerCameraFocus_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ResetPlayerCameraFocus
		{
			PocoInterface = value
		};
	}

	public ResetPlayerCameraFocus_SetValue ToSetValue()
	{
		return new ResetPlayerCameraFocus_SetValue
		{
			ResetType = ResetType,
			FadeInTime = FadeInTime,
			CannotInterrupt = CannotInterrupt,
			Duration = Duration
		};
	}
}
