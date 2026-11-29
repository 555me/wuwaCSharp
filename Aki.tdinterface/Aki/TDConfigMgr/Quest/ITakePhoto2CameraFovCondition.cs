using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2CameraFovCondition
{
	protected Aki.TDConfigMgr.Quest.Fb.ITakePhoto2CameraFovCondition? FbInstance;

	protected ITakePhoto2CameraFovCondition_SetValue? PocoInterface;

	public virtual int MinFov
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinFov;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MinFov;
		}
		set
		{
			GetOrCreatePoco().MinFov = value;
		}
	}

	public virtual int MaxFov
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxFov;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxFov;
		}
		set
		{
			GetOrCreatePoco().MaxFov = value;
		}
	}

	private ITakePhoto2CameraFovCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2CameraFovCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2CameraFovCondition_SetValue());
	}

	public static ITakePhoto2CameraFovCondition Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2CameraFovCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2CameraFovCondition
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2CameraFovCondition CreateFromSetValue(ITakePhoto2CameraFovCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2CameraFovCondition
		{
			PocoInterface = value
		};
	}

	public ITakePhoto2CameraFovCondition_SetValue ToSetValue()
	{
		return new ITakePhoto2CameraFovCondition_SetValue
		{
			MinFov = MinFov,
			MaxFov = MaxFov
		};
	}
}
