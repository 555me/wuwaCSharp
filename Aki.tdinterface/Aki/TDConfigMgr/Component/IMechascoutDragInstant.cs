using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMechascoutDragInstant : IMechascoutDragTypeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IMechascoutDragInstant? FbInstance;

	protected new IMechascoutDragInstant_SetValue? PocoInterface;

	public override EMechascoutDragType Type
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

	private IMechascoutDragInstant_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IMechascoutDragInstant_SetValue());
	}

	public static IMechascoutDragInstant Create(Aki.TDConfigMgr.Component.Fb.IMechascoutDragInstant? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechascoutDragInstant
		{
			FbInstance = instance
		};
	}

	public static IMechascoutDragInstant CreateFromSetValue(IMechascoutDragInstant_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechascoutDragInstant
		{
			PocoInterface = value
		};
	}

	public new IMechascoutDragInstant_SetValue ToSetValue()
	{
		return new IMechascoutDragInstant_SetValue
		{
			Type = Type
		};
	}
}
