using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2BeforeYourEyesMode : ITakePhoto2ModeBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITakePhoto2BeforeYourEyesMode? FbInstance;

	protected new ITakePhoto2BeforeYourEyesMode_SetValue? PocoInterface;

	private ITakePhoto2SuccessCameraRestriction _SuccessCameraRestrictionCache;

	private bool _SuccessCameraRestrictionInited;

	public override ETakePhoto2Mode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETakePhoto2Mode.BeforeYourEyes;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ITakePhoto2SuccessCameraBehaviorBase SuccessCameraBehavior
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SuccessCameraBehavior;
			}
			return PocoInterface?.SuccessCameraBehavior;
		}
		set
		{
			GetOrCreatePoco().SuccessCameraBehavior = value;
		}
	}

	public virtual ITakePhoto2SuccessCameraRestriction? SuccessCameraRestriction
	{
		get
		{
			if (_SuccessCameraRestrictionInited)
			{
				return _SuccessCameraRestrictionCache;
			}
			_SuccessCameraRestrictionInited = true;
			if (FbInstance != null)
			{
				_SuccessCameraRestrictionCache = ITakePhoto2SuccessCameraRestriction.Create(FbInstance.SuccessCameraRestriction);
			}
			else
			{
				_SuccessCameraRestrictionCache = PocoInterface?.SuccessCameraRestriction;
			}
			return _SuccessCameraRestrictionCache;
		}
		set
		{
			GetOrCreatePoco().SuccessCameraRestriction = value;
			_SuccessCameraRestrictionInited = false;
		}
	}

	private ITakePhoto2BeforeYourEyesMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2BeforeYourEyesMode_SetValue());
	}

	public static ITakePhoto2BeforeYourEyesMode Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2BeforeYourEyesMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2BeforeYourEyesMode
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2BeforeYourEyesMode CreateFromSetValue(ITakePhoto2BeforeYourEyesMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2BeforeYourEyesMode
		{
			PocoInterface = value
		};
	}

	public new ITakePhoto2BeforeYourEyesMode_SetValue ToSetValue()
	{
		return new ITakePhoto2BeforeYourEyesMode_SetValue
		{
			Type = Type,
			SuccessCameraBehavior = SuccessCameraBehavior,
			SuccessCameraRestriction = SuccessCameraRestriction
		};
	}
}
