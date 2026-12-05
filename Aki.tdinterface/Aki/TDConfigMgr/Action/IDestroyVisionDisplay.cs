using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDestroyVisionDisplay : IDestroyDynamicEntitiesType
{
	protected new Aki.TDConfigMgr.Action.Fb.IDestroyVisionDisplay? FbInstance;

	protected new IDestroyVisionDisplay_SetValue? PocoInterface;

	public override EDynamicEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDynamicEntityType.VisionDisplay;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDestroyVisionDisplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDestroyVisionDisplay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDestroyVisionDisplay_SetValue());
	}

	public static IDestroyVisionDisplay Create(Aki.TDConfigMgr.Action.Fb.IDestroyVisionDisplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDestroyVisionDisplay
		{
			FbInstance = instance
		};
	}

	public static IDestroyVisionDisplay CreateFromSetValue(IDestroyVisionDisplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDestroyVisionDisplay
		{
			PocoInterface = value
		};
	}

	public new IDestroyVisionDisplay_SetValue ToSetValue()
	{
		return new IDestroyVisionDisplay_SetValue
		{
			Type = Type
		};
	}
}
