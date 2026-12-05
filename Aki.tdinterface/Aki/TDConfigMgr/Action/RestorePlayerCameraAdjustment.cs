using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RestorePlayerCameraAdjustment : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RestorePlayerCameraAdjustment? FbInstance;

	protected RestorePlayerCameraAdjustment_SetValue? PocoInterface;

	private IResetFocusConfig _ResetFocusCache;

	private bool _ResetFocusInited;

	public virtual IResetFocusConfig? ResetFocus
	{
		get
		{
			if (_ResetFocusInited)
			{
				return _ResetFocusCache;
			}
			_ResetFocusInited = true;
			if (FbInstance != null)
			{
				_ResetFocusCache = IResetFocusConfig.Create(FbInstance.ResetFocus);
			}
			else
			{
				_ResetFocusCache = PocoInterface?.ResetFocus;
			}
			return _ResetFocusCache;
		}
		set
		{
			GetOrCreatePoco().ResetFocus = value;
			_ResetFocusInited = false;
		}
	}

	public virtual string? SubScreenKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SubScreenKey;
			}
			return PocoInterface?.SubScreenKey;
		}
		set
		{
			GetOrCreatePoco().SubScreenKey = value;
		}
	}

	private RestorePlayerCameraAdjustment_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RestorePlayerCameraAdjustment 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RestorePlayerCameraAdjustment_SetValue());
	}

	public static RestorePlayerCameraAdjustment Create(Aki.TDConfigMgr.Action.Fb.RestorePlayerCameraAdjustment? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RestorePlayerCameraAdjustment
		{
			FbInstance = instance
		};
	}

	public static RestorePlayerCameraAdjustment CreateFromSetValue(RestorePlayerCameraAdjustment_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RestorePlayerCameraAdjustment
		{
			PocoInterface = value
		};
	}

	public RestorePlayerCameraAdjustment_SetValue ToSetValue()
	{
		return new RestorePlayerCameraAdjustment_SetValue
		{
			ResetFocus = ResetFocus,
			SubScreenKey = SubScreenKey
		};
	}
}
