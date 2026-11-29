using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMechascoutDragTypeBase
{
	protected Aki.TDConfigMgr.Component.Fb.IMechascoutDragTypeBase? FbInstance;

	protected IMechascoutDragTypeBase_SetValue? PocoInterface;

	public virtual EMechascoutDragType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMechascoutDragType.Instant;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMechascoutDragTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechascoutDragTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechascoutDragTypeBase_SetValue());
	}

	public static IMechascoutDragTypeBase Create(Aki.TDConfigMgr.Component.Fb.IMechascoutDragTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechascoutDragTypeBase
		{
			FbInstance = instance
		};
	}

	public static IMechascoutDragTypeBase CreateFromSetValue(IMechascoutDragTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechascoutDragTypeBase
		{
			PocoInterface = value
		};
	}

	public IMechascoutDragTypeBase_SetValue ToSetValue()
	{
		return new IMechascoutDragTypeBase_SetValue
		{
			Type = Type
		};
	}
}
