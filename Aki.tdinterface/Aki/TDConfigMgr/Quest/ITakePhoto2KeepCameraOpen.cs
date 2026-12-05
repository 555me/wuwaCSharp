using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2KeepCameraOpen : ITakePhoto2SuccessCameraBehaviorBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITakePhoto2KeepCameraOpen? FbInstance;

	protected new ITakePhoto2KeepCameraOpen_SetValue? PocoInterface;

	public override ETakePhoto2SuccessCameraBehavior Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETakePhoto2SuccessCameraBehavior.KeepOpen;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITakePhoto2KeepCameraOpen_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2KeepCameraOpen 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2KeepCameraOpen_SetValue());
	}

	public static ITakePhoto2KeepCameraOpen Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2KeepCameraOpen? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2KeepCameraOpen
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2KeepCameraOpen CreateFromSetValue(ITakePhoto2KeepCameraOpen_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2KeepCameraOpen
		{
			PocoInterface = value
		};
	}

	public new ITakePhoto2KeepCameraOpen_SetValue ToSetValue()
	{
		return new ITakePhoto2KeepCameraOpen_SetValue
		{
			Type = Type
		};
	}
}
