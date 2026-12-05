using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowCameraShake
{
	protected Aki.TDConfigMgr.Action.Fb.IFlowCameraShake? FbInstance;

	protected IFlowCameraShake_SetValue? PocoInterface;

	public virtual string CameraShakeBp
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CameraShakeBp;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.CameraShakeBp;
		}
		set
		{
			GetOrCreatePoco().CameraShakeBp = value;
		}
	}

	private IFlowCameraShake_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowCameraShake 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowCameraShake_SetValue());
	}

	public static IFlowCameraShake Create(Aki.TDConfigMgr.Action.Fb.IFlowCameraShake? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowCameraShake
		{
			FbInstance = instance
		};
	}

	public static IFlowCameraShake CreateFromSetValue(IFlowCameraShake_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowCameraShake
		{
			PocoInterface = value
		};
	}

	public IFlowCameraShake_SetValue ToSetValue()
	{
		return new IFlowCameraShake_SetValue
		{
			CameraShakeBp = CameraShakeBp
		};
	}
}
