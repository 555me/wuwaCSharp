using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGazePerformance
{
	protected Aki.TDConfigMgr.Component.Fb.IGazePerformance? FbInstance;

	protected IGazePerformance_SetValue? PocoInterface;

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

	private IGazePerformance_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGazePerformance 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGazePerformance_SetValue());
	}

	public static IGazePerformance Create(Aki.TDConfigMgr.Component.Fb.IGazePerformance? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGazePerformance
		{
			FbInstance = instance
		};
	}

	public static IGazePerformance CreateFromSetValue(IGazePerformance_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGazePerformance
		{
			PocoInterface = value
		};
	}

	public IGazePerformance_SetValue ToSetValue()
	{
		return new IGazePerformance_SetValue
		{
			FadeInTime = FadeInTime,
			StayTime = StayTime,
			FadeOutTime = FadeOutTime,
			LockCamera = LockCamera
		};
	}
}
