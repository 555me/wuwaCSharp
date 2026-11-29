using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICameraData
{
	protected Aki.TDConfigMgr.Action.Fb.ICameraData? FbInstance;

	protected ICameraData_SetValue? PocoInterface;

	private IFlowTemplateMode _CameraCache;

	private bool _CameraInited;

	private SetCameraAnim _CameraAnimCache;

	private bool _CameraAnimInited;

	public virtual IFlowTemplateMode Camera
	{
		get
		{
			if (_CameraInited)
			{
				return _CameraCache;
			}
			_CameraInited = true;
			if (FbInstance != null)
			{
				_CameraCache = IFlowTemplateMode.Create(FbInstance.Camera);
			}
			else
			{
				_CameraCache = PocoInterface?.Camera;
			}
			return _CameraCache;
		}
		set
		{
			GetOrCreatePoco().Camera = value;
			_CameraInited = false;
		}
	}

	public virtual SetCameraAnim? CameraAnim
	{
		get
		{
			if (_CameraAnimInited)
			{
				return _CameraAnimCache;
			}
			_CameraAnimInited = true;
			if (FbInstance != null)
			{
				_CameraAnimCache = SetCameraAnim.Create(FbInstance.CameraAnim);
			}
			else
			{
				_CameraAnimCache = PocoInterface?.CameraAnim;
			}
			return _CameraAnimCache;
		}
		set
		{
			GetOrCreatePoco().CameraAnim = value;
			_CameraAnimInited = false;
		}
	}

	private ICameraData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICameraData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICameraData_SetValue());
	}

	public static ICameraData Create(Aki.TDConfigMgr.Action.Fb.ICameraData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraData
		{
			FbInstance = instance
		};
	}

	public static ICameraData CreateFromSetValue(ICameraData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraData
		{
			PocoInterface = value
		};
	}

	public ICameraData_SetValue ToSetValue()
	{
		return new ICameraData_SetValue
		{
			Camera = Camera,
			CameraAnim = CameraAnim
		};
	}
}
