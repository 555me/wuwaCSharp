using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TriggerCameraShake : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TriggerCameraShake? FbInstance;

	protected TriggerCameraShake_SetValue? PocoInterface;

	public virtual ICameraShakeConfig CameraShakeConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CameraShakeConfig;
			}
			return PocoInterface?.CameraShakeConfig;
		}
		set
		{
			GetOrCreatePoco().CameraShakeConfig = value;
		}
	}

	public virtual string CameraShakeBp
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CameraShakeBp;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.CameraShakeBp;
		}
		set
		{
			GetOrCreatePoco().CameraShakeBp = value;
		}
	}

	private TriggerCameraShake_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TriggerCameraShake 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TriggerCameraShake_SetValue());
	}

	public static TriggerCameraShake Create(Aki.TDConfigMgr.Action.Fb.TriggerCameraShake? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TriggerCameraShake
		{
			FbInstance = instance
		};
	}

	public static TriggerCameraShake CreateFromSetValue(TriggerCameraShake_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TriggerCameraShake
		{
			PocoInterface = value
		};
	}

	public TriggerCameraShake_SetValue ToSetValue()
	{
		return new TriggerCameraShake_SetValue
		{
			CameraShakeConfig = CameraShakeConfig,
			CameraShakeBp = CameraShakeBp
		};
	}
}
