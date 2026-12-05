using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2CloseCameraAfterFinishActions : ITakePhoto2SuccessCameraBehaviorBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITakePhoto2CloseCameraAfterFinishActions? FbInstance;

	protected new ITakePhoto2CloseCameraAfterFinishActions_SetValue? PocoInterface;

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

	private ITakePhoto2CloseCameraAfterFinishActions_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2CloseCameraAfterFinishActions 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2CloseCameraAfterFinishActions_SetValue());
	}

	public static ITakePhoto2CloseCameraAfterFinishActions Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2CloseCameraAfterFinishActions? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2CloseCameraAfterFinishActions
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2CloseCameraAfterFinishActions CreateFromSetValue(ITakePhoto2CloseCameraAfterFinishActions_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2CloseCameraAfterFinishActions
		{
			PocoInterface = value
		};
	}

	public new ITakePhoto2CloseCameraAfterFinishActions_SetValue ToSetValue()
	{
		return new ITakePhoto2CloseCameraAfterFinishActions_SetValue
		{
			Type = Type
		};
	}
}
