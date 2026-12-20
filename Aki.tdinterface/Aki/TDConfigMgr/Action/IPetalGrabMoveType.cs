using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPetalGrabMoveType
{
	protected Aki.TDConfigMgr.Action.Fb.IPetalGrabMoveType? FbInstance;

	protected IPetalGrabMoveType_SetValue? PocoInterface;

	public virtual EPetalGrabMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPetalGrabMoveType.Linear;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPetalGrabMoveType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPetalGrabMoveType_SetValue());
	}

	public static IPetalGrabMoveType Create(Aki.TDConfigMgr.Action.Fb.IPetalGrabMoveType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPetalGrabMoveType
		{
			FbInstance = instance
		};
	}

	public static IPetalGrabMoveType CreateFromSetValue(IPetalGrabMoveType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPetalGrabMoveType
		{
			PocoInterface = value
		};
	}

	public IPetalGrabMoveType_SetValue ToSetValue()
	{
		return new IPetalGrabMoveType_SetValue
		{
			Type = Type
		};
	}
}
