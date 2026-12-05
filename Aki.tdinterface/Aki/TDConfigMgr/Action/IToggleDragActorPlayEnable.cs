using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IToggleDragActorPlayEnable : IToggleDragActorPlayType
{
	protected new Aki.TDConfigMgr.Action.Fb.IToggleDragActorPlayEnable? FbInstance;

	protected new IToggleDragActorPlayEnable_SetValue? PocoInterface;

	private IFixedCameraConfig _CameraConfigCache;

	private bool _CameraConfigInited;

	public override EToggleDragActorPlayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EToggleDragActorPlayType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IFixedCameraConfig CameraConfig
	{
		get
		{
			if (_CameraConfigInited)
			{
				return _CameraConfigCache;
			}
			_CameraConfigInited = true;
			if (FbInstance != null)
			{
				_CameraConfigCache = IFixedCameraConfig.Create(FbInstance.CameraConfig);
			}
			else
			{
				_CameraConfigCache = PocoInterface?.CameraConfig;
			}
			return _CameraConfigCache;
		}
		set
		{
			GetOrCreatePoco().CameraConfig = value;
			_CameraConfigInited = false;
		}
	}

	public virtual string? TidMainText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidMainText;
			}
			return PocoInterface?.TidMainText;
		}
		set
		{
			GetOrCreatePoco().TidMainText = value;
		}
	}

	public virtual string? TidSubText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidSubText;
			}
			return PocoInterface?.TidSubText;
		}
		set
		{
			GetOrCreatePoco().TidSubText = value;
		}
	}

	public virtual string? TidHintText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidHintText;
			}
			return PocoInterface?.TidHintText;
		}
		set
		{
			GetOrCreatePoco().TidHintText = value;
		}
	}

	public virtual bool? KeepDialog
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepDialog;
			}
			return PocoInterface?.KeepDialog;
		}
		set
		{
			GetOrCreatePoco().KeepDialog = value;
		}
	}

	public virtual bool? DisableExit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableExit;
			}
			return PocoInterface?.DisableExit;
		}
		set
		{
			GetOrCreatePoco().DisableExit = value;
		}
	}

	public virtual string? EdTidMainText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidMainText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidMainText = value;
		}
	}

	public virtual string? EdTidSubText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidSubText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidSubText = value;
		}
	}

	public virtual string? EdTidHintText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidHintText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidHintText = value;
		}
	}

	private IToggleDragActorPlayEnable_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IToggleDragActorPlayEnable 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IToggleDragActorPlayEnable_SetValue());
	}

	public static IToggleDragActorPlayEnable Create(Aki.TDConfigMgr.Action.Fb.IToggleDragActorPlayEnable? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IToggleDragActorPlayEnable
		{
			FbInstance = instance
		};
	}

	public static IToggleDragActorPlayEnable CreateFromSetValue(IToggleDragActorPlayEnable_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IToggleDragActorPlayEnable
		{
			PocoInterface = value
		};
	}

	public new IToggleDragActorPlayEnable_SetValue ToSetValue()
	{
		return new IToggleDragActorPlayEnable_SetValue
		{
			Type = Type,
			CameraConfig = CameraConfig,
			TidMainText = TidMainText,
			TidSubText = TidSubText,
			TidHintText = TidHintText,
			KeepDialog = KeepDialog,
			DisableExit = DisableExit,
			EdTidMainText = EdTidMainText,
			EdTidSubText = EdTidSubText,
			EdTidHintText = EdTidHintText
		};
	}
}
