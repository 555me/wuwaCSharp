using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPhotographCameraParams
{
	protected Aki.TDConfigMgr.Action.Fb.IPhotographCameraParams? FbInstance;

	protected IPhotographCameraParams_SetValue? PocoInterface;

	private IPhotographCameraTransformAbsolute _CameraTransformCache;

	private bool _CameraTransformInited;

	public virtual IPhotographCameraTransformAbsolute? CameraTransform
	{
		get
		{
			if (_CameraTransformInited)
			{
				return _CameraTransformCache;
			}
			_CameraTransformInited = true;
			if (FbInstance != null)
			{
				_CameraTransformCache = IPhotographCameraTransformAbsolute.Create(FbInstance.CameraTransform);
			}
			else
			{
				_CameraTransformCache = PocoInterface?.CameraTransform;
			}
			return _CameraTransformCache;
		}
		set
		{
			GetOrCreatePoco().CameraTransform = value;
			_CameraTransformInited = false;
		}
	}

	public virtual float? Fov
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Fov;
			}
			return PocoInterface?.Fov;
		}
		set
		{
			GetOrCreatePoco().Fov = value;
		}
	}

	private IPhotographCameraParams_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhotographCameraParams 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhotographCameraParams_SetValue());
	}

	public static IPhotographCameraParams Create(Aki.TDConfigMgr.Action.Fb.IPhotographCameraParams? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhotographCameraParams
		{
			FbInstance = instance
		};
	}

	public static IPhotographCameraParams CreateFromSetValue(IPhotographCameraParams_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhotographCameraParams
		{
			PocoInterface = value
		};
	}

	public IPhotographCameraParams_SetValue ToSetValue()
	{
		return new IPhotographCameraParams_SetValue
		{
			CameraTransform = CameraTransform,
			Fov = Fov
		};
	}
}
