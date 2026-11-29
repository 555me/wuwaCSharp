using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAdjustFixedCameraRotateConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IAdjustFixedCameraRotateConfig? FbInstance;

	protected IAdjustFixedCameraRotateConfig_SetValue? PocoInterface;

	public virtual float YawLimitMin
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.YawLimitMin;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.YawLimitMin;
		}
		set
		{
			GetOrCreatePoco().YawLimitMin = value;
		}
	}

	public virtual float YawLimitMax
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.YawLimitMax;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.YawLimitMax;
		}
		set
		{
			GetOrCreatePoco().YawLimitMax = value;
		}
	}

	public virtual float PitchLimitMin
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PitchLimitMin;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.PitchLimitMin;
		}
		set
		{
			GetOrCreatePoco().PitchLimitMin = value;
		}
	}

	public virtual float PitchLimitMax
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PitchLimitMax;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.PitchLimitMax;
		}
		set
		{
			GetOrCreatePoco().PitchLimitMax = value;
		}
	}

	public virtual float YawRotateSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.YawRotateSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.YawRotateSpeed;
		}
		set
		{
			GetOrCreatePoco().YawRotateSpeed = value;
		}
	}

	public virtual float PitchRotateSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PitchRotateSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.PitchRotateSpeed;
		}
		set
		{
			GetOrCreatePoco().PitchRotateSpeed = value;
		}
	}

	private IAdjustFixedCameraRotateConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAdjustFixedCameraRotateConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAdjustFixedCameraRotateConfig_SetValue());
	}

	public static IAdjustFixedCameraRotateConfig Create(Aki.TDConfigMgr.Action.Fb.IAdjustFixedCameraRotateConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAdjustFixedCameraRotateConfig
		{
			FbInstance = instance
		};
	}

	public static IAdjustFixedCameraRotateConfig CreateFromSetValue(IAdjustFixedCameraRotateConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAdjustFixedCameraRotateConfig
		{
			PocoInterface = value
		};
	}

	public IAdjustFixedCameraRotateConfig_SetValue ToSetValue()
	{
		return new IAdjustFixedCameraRotateConfig_SetValue
		{
			YawLimitMin = YawLimitMin,
			YawLimitMax = YawLimitMax,
			PitchLimitMin = PitchLimitMin,
			PitchLimitMax = PitchLimitMax,
			YawRotateSpeed = YawRotateSpeed,
			PitchRotateSpeed = PitchRotateSpeed
		};
	}
}
