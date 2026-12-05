using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPetalGrabMoveLinear : IPetalGrabMoveType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPetalGrabMoveLinear? FbInstance;

	protected new IPetalGrabMoveLinear_SetValue? PocoInterface;

	public override EPetalGrabMoveType Type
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

	public virtual int StartHalfWidth
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartHalfWidth;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.StartHalfWidth;
		}
		set
		{
			GetOrCreatePoco().StartHalfWidth = value;
		}
	}

	public virtual int EndHalfWidth
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndHalfWidth;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EndHalfWidth;
		}
		set
		{
			GetOrCreatePoco().EndHalfWidth = value;
		}
	}

	private IPetalGrabMoveLinear_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPetalGrabMoveLinear 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPetalGrabMoveLinear_SetValue());
	}

	public static IPetalGrabMoveLinear Create(Aki.TDConfigMgr.Action.Fb.IPetalGrabMoveLinear? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPetalGrabMoveLinear
		{
			FbInstance = instance
		};
	}

	public static IPetalGrabMoveLinear CreateFromSetValue(IPetalGrabMoveLinear_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPetalGrabMoveLinear
		{
			PocoInterface = value
		};
	}

	public new IPetalGrabMoveLinear_SetValue ToSetValue()
	{
		return new IPetalGrabMoveLinear_SetValue
		{
			Type = Type,
			StartHalfWidth = StartHalfWidth,
			EndHalfWidth = EndHalfWidth
		};
	}
}
