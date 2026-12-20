using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IConveyorBeltMove
{
	protected Aki.TDConfigMgr.Component.Fb.IConveyorBeltMove? FbInstance;

	protected IConveyorBeltMove_SetValue? PocoInterface;

	public virtual EConveyorBeltMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EConveyorBeltMoveType.FixSpeed;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IConveyorBeltMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IConveyorBeltMove_SetValue());
	}

	public static IConveyorBeltMove Create(Aki.TDConfigMgr.Component.Fb.IConveyorBeltMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IConveyorBeltMove
		{
			FbInstance = instance
		};
	}

	public static IConveyorBeltMove CreateFromSetValue(IConveyorBeltMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IConveyorBeltMove
		{
			PocoInterface = value
		};
	}

	public IConveyorBeltMove_SetValue ToSetValue()
	{
		return new IConveyorBeltMove_SetValue
		{
			Type = Type
		};
	}
}
