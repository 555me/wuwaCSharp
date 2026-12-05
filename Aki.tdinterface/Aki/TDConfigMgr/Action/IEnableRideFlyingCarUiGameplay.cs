using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnableRideFlyingCarUiGameplay : IToggleRideFlyingCarUiGameplayConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnableRideFlyingCarUiGameplay? FbInstance;

	protected new IEnableRideFlyingCarUiGameplay_SetValue? PocoInterface;

	public override EToggleRideFlyingCarUiGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EToggleRideFlyingCarUiGameplayType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int? FirstPersonCameraTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FirstPersonCameraTag;
			}
			return PocoInterface?.FirstPersonCameraTag;
		}
		set
		{
			GetOrCreatePoco().FirstPersonCameraTag = value;
		}
	}

	public virtual int? ThirdPersonCameraTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ThirdPersonCameraTag;
			}
			return PocoInterface?.ThirdPersonCameraTag;
		}
		set
		{
			GetOrCreatePoco().ThirdPersonCameraTag = value;
		}
	}

	private IEnableRideFlyingCarUiGameplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableRideFlyingCarUiGameplay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableRideFlyingCarUiGameplay_SetValue());
	}

	public static IEnableRideFlyingCarUiGameplay Create(Aki.TDConfigMgr.Action.Fb.IEnableRideFlyingCarUiGameplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableRideFlyingCarUiGameplay
		{
			FbInstance = instance
		};
	}

	public static IEnableRideFlyingCarUiGameplay CreateFromSetValue(IEnableRideFlyingCarUiGameplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableRideFlyingCarUiGameplay
		{
			PocoInterface = value
		};
	}

	public new IEnableRideFlyingCarUiGameplay_SetValue ToSetValue()
	{
		return new IEnableRideFlyingCarUiGameplay_SetValue
		{
			Type = Type,
			FirstPersonCameraTag = FirstPersonCameraTag,
			ThirdPersonCameraTag = ThirdPersonCameraTag
		};
	}
}
