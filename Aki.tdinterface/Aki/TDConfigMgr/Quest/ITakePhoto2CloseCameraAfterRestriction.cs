using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2CloseCameraAfterRestriction : ITakePhoto2SuccessCameraBehaviorBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITakePhoto2CloseCameraAfterRestriction? FbInstance;

	protected new ITakePhoto2CloseCameraAfterRestriction_SetValue? PocoInterface;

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

	private ITakePhoto2CloseCameraAfterRestriction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2CloseCameraAfterRestriction_SetValue());
	}

	public static ITakePhoto2CloseCameraAfterRestriction Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2CloseCameraAfterRestriction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2CloseCameraAfterRestriction
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2CloseCameraAfterRestriction CreateFromSetValue(ITakePhoto2CloseCameraAfterRestriction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2CloseCameraAfterRestriction
		{
			PocoInterface = value
		};
	}

	public new ITakePhoto2CloseCameraAfterRestriction_SetValue ToSetValue()
	{
		return new ITakePhoto2CloseCameraAfterRestriction_SetValue
		{
			Type = Type
		};
	}
}
