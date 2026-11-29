using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPhotographCameraTransformBase
{
	protected Aki.TDConfigMgr.Action.Fb.IPhotographCameraTransformBase? FbInstance;

	protected IPhotographCameraTransformBase_SetValue? PocoInterface;

	public virtual EPhotographCameraTransform Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPhotographCameraTransform.Absolute;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPhotographCameraTransformBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhotographCameraTransformBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhotographCameraTransformBase_SetValue());
	}

	public static IPhotographCameraTransformBase Create(Aki.TDConfigMgr.Action.Fb.IPhotographCameraTransformBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhotographCameraTransformBase
		{
			FbInstance = instance
		};
	}

	public static IPhotographCameraTransformBase CreateFromSetValue(IPhotographCameraTransformBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhotographCameraTransformBase
		{
			PocoInterface = value
		};
	}

	public IPhotographCameraTransformBase_SetValue ToSetValue()
	{
		return new IPhotographCameraTransformBase_SetValue
		{
			Type = Type
		};
	}
}
