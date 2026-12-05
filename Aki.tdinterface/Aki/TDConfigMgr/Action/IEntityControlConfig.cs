using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEntityControlConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IEntityControlConfig? FbInstance;

	protected IEntityControlConfig_SetValue? PocoInterface;

	public virtual bool? IsControlPlayer
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsControlPlayer;
			}
			return PocoInterface?.IsControlPlayer;
		}
		set
		{
			GetOrCreatePoco().IsControlPlayer = value;
		}
	}

	public virtual bool? HideSkipButton
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HideSkipButton;
			}
			return PocoInterface?.HideSkipButton;
		}
		set
		{
			GetOrCreatePoco().HideSkipButton = value;
		}
	}

	public virtual EEntityControlCameraMode? CameraMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CameraMode;
			}
			return PocoInterface?.CameraMode;
		}
		set
		{
			GetOrCreatePoco().CameraMode = value;
		}
	}

	private IEntityControlConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityControlConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityControlConfig_SetValue());
	}

	public static IEntityControlConfig Create(Aki.TDConfigMgr.Action.Fb.IEntityControlConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityControlConfig
		{
			FbInstance = instance
		};
	}

	public static IEntityControlConfig CreateFromSetValue(IEntityControlConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityControlConfig
		{
			PocoInterface = value
		};
	}

	public IEntityControlConfig_SetValue ToSetValue()
	{
		return new IEntityControlConfig_SetValue
		{
			IsControlPlayer = IsControlPlayer,
			HideSkipButton = HideSkipButton,
			CameraMode = CameraMode
		};
	}
}
