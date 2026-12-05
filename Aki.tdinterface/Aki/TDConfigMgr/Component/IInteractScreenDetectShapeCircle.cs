using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractScreenDetectShapeCircle : IInteractScreenDetectShapeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IInteractScreenDetectShapeCircle? FbInstance;

	protected new IInteractScreenDetectShapeCircle_SetValue? PocoInterface;

	public override EInteractScreenDetectShape Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractScreenDetectShape.Circle;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float RadiusRatio
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RadiusRatio;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RadiusRatio;
		}
		set
		{
			GetOrCreatePoco().RadiusRatio = value;
		}
	}

	private IInteractScreenDetectShapeCircle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractScreenDetectShapeCircle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractScreenDetectShapeCircle_SetValue());
	}

	public static IInteractScreenDetectShapeCircle Create(Aki.TDConfigMgr.Component.Fb.IInteractScreenDetectShapeCircle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractScreenDetectShapeCircle
		{
			FbInstance = instance
		};
	}

	public static IInteractScreenDetectShapeCircle CreateFromSetValue(IInteractScreenDetectShapeCircle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractScreenDetectShapeCircle
		{
			PocoInterface = value
		};
	}

	public new IInteractScreenDetectShapeCircle_SetValue ToSetValue()
	{
		return new IInteractScreenDetectShapeCircle_SetValue
		{
			Type = Type,
			RadiusRatio = RadiusRatio
		};
	}
}
