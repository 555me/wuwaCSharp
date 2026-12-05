using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMechascoutDragLongPress : IMechascoutDragTypeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IMechascoutDragLongPress? FbInstance;

	protected new IMechascoutDragLongPress_SetValue? PocoInterface;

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

	public virtual float LongPressDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LongPressDuration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.LongPressDuration;
		}
		set
		{
			GetOrCreatePoco().LongPressDuration = value;
		}
	}

	private IMechascoutDragLongPress_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechascoutDragLongPress 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechascoutDragLongPress_SetValue());
	}

	public static IMechascoutDragLongPress Create(Aki.TDConfigMgr.Component.Fb.IMechascoutDragLongPress? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechascoutDragLongPress
		{
			FbInstance = instance
		};
	}

	public static IMechascoutDragLongPress CreateFromSetValue(IMechascoutDragLongPress_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechascoutDragLongPress
		{
			PocoInterface = value
		};
	}

	public new IMechascoutDragLongPress_SetValue ToSetValue()
	{
		return new IMechascoutDragLongPress_SetValue
		{
			Type = Type,
			LongPressDuration = LongPressDuration
		};
	}
}
