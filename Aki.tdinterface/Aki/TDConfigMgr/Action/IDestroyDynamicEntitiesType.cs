using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDestroyDynamicEntitiesType
{
	protected Aki.TDConfigMgr.Action.Fb.IDestroyDynamicEntitiesType? FbInstance;

	protected IDestroyDynamicEntitiesType_SetValue? PocoInterface;

	public virtual EDynamicEntityType Type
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

	private IDestroyDynamicEntitiesType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDestroyDynamicEntitiesType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDestroyDynamicEntitiesType_SetValue());
	}

	public static IDestroyDynamicEntitiesType Create(Aki.TDConfigMgr.Action.Fb.IDestroyDynamicEntitiesType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDestroyDynamicEntitiesType
		{
			FbInstance = instance
		};
	}

	public static IDestroyDynamicEntitiesType CreateFromSetValue(IDestroyDynamicEntitiesType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDestroyDynamicEntitiesType
		{
			PocoInterface = value
		};
	}

	public IDestroyDynamicEntitiesType_SetValue ToSetValue()
	{
		return new IDestroyDynamicEntitiesType_SetValue
		{
			Type = Type
		};
	}
}
