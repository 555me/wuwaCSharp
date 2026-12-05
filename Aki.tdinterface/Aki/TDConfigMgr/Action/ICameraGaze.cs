using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICameraGaze
{
	protected Aki.TDConfigMgr.Action.Fb.ICameraGaze? FbInstance;

	protected ICameraGaze_SetValue? PocoInterface;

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

	public virtual float StayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StayTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.StayTime;
		}
		set
		{
			GetOrCreatePoco().StayTime = value;
		}
	}

	public virtual float? FadeOutTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeOutTime;
			}
			return PocoInterface?.FadeOutTime;
		}
		set
		{
			GetOrCreatePoco().FadeOutTime = value;
		}
	}

	public virtual bool? LockCamera
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LockCamera;
			}
			return PocoInterface?.LockCamera;
		}
		set
		{
			GetOrCreatePoco().LockCamera = value;
		}
	}

	public virtual int LockPriority
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LockPriority;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LockPriority;
		}
		set
		{
			GetOrCreatePoco().LockPriority = value;
		}
	}

	public virtual bool? GazeInHook
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GazeInHook;
			}
			return PocoInterface?.GazeInHook;
		}
		set
		{
			GetOrCreatePoco().GazeInHook = value;
		}
	}

	private ICameraGaze_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICameraGaze 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICameraGaze_SetValue());
	}

	public static ICameraGaze Create(Aki.TDConfigMgr.Action.Fb.ICameraGaze? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraGaze
		{
			FbInstance = instance
		};
	}

	public static ICameraGaze CreateFromSetValue(ICameraGaze_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraGaze
		{
			PocoInterface = value
		};
	}

	public ICameraGaze_SetValue ToSetValue()
	{
		return new ICameraGaze_SetValue
		{
			FadeInTime = FadeInTime,
			StayTime = StayTime,
			FadeOutTime = FadeOutTime,
			LockCamera = LockCamera,
			LockPriority = LockPriority,
			GazeInHook = GazeInHook
		};
	}
}
