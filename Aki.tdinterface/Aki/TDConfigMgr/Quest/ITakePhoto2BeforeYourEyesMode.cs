using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2BeforeYourEyesMode : ITakePhoto2ModeBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITakePhoto2BeforeYourEyesMode? FbInstance;

	protected new ITakePhoto2BeforeYourEyesMode_SetValue? PocoInterface;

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

	private ITakePhoto2BeforeYourEyesMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2BeforeYourEyesMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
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
			SuccessCameraBehavior = SuccessCameraBehavior
		};
	}
}
