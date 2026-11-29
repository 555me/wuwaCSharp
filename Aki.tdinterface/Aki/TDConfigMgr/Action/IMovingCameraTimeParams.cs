using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMovingCameraTimeParams
{
	protected Aki.TDConfigMgr.Action.Fb.IMovingCameraTimeParams? FbInstance;

	protected IMovingCameraTimeParams_SetValue? PocoInterface;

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

	public virtual float AfterFadeInStayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AfterFadeInStayTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.AfterFadeInStayTime;
		}
		set
		{
			GetOrCreatePoco().AfterFadeInStayTime = value;
		}
	}

	public virtual float FadeOutTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeOutTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FadeOutTime;
		}
		set
		{
			GetOrCreatePoco().FadeOutTime = value;
		}
	}

	public virtual float BeforeFadeOutStayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BeforeFadeOutStayTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.BeforeFadeOutStayTime;
		}
		set
		{
			GetOrCreatePoco().BeforeFadeOutStayTime = value;
		}
	}

	private IMovingCameraTimeParams_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMovingCameraTimeParams 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMovingCameraTimeParams_SetValue());
	}

	public static IMovingCameraTimeParams Create(Aki.TDConfigMgr.Action.Fb.IMovingCameraTimeParams? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMovingCameraTimeParams
		{
			FbInstance = instance
		};
	}

	public static IMovingCameraTimeParams CreateFromSetValue(IMovingCameraTimeParams_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMovingCameraTimeParams
		{
			PocoInterface = value
		};
	}

	public IMovingCameraTimeParams_SetValue ToSetValue()
	{
		return new IMovingCameraTimeParams_SetValue
		{
			FadeInTime = FadeInTime,
			AfterFadeInStayTime = AfterFadeInStayTime,
			FadeOutTime = FadeOutTime,
			BeforeFadeOutStayTime = BeforeFadeOutStayTime
		};
	}
}
