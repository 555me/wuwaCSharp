using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractScreenDetectShapeBase
{
	protected Aki.TDConfigMgr.Component.Fb.IInteractScreenDetectShapeBase? FbInstance;

	protected IInteractScreenDetectShapeBase_SetValue? PocoInterface;

	public virtual EInteractScreenDetectShape Type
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

	private IInteractScreenDetectShapeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractScreenDetectShapeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractScreenDetectShapeBase_SetValue());
	}

	public static IInteractScreenDetectShapeBase Create(Aki.TDConfigMgr.Component.Fb.IInteractScreenDetectShapeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractScreenDetectShapeBase
		{
			FbInstance = instance
		};
	}

	public static IInteractScreenDetectShapeBase CreateFromSetValue(IInteractScreenDetectShapeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractScreenDetectShapeBase
		{
			PocoInterface = value
		};
	}

	public IInteractScreenDetectShapeBase_SetValue ToSetValue()
	{
		return new IInteractScreenDetectShapeBase_SetValue
		{
			Type = Type
		};
	}
}
