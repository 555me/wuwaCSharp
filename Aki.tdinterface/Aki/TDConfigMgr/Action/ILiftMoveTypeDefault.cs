using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiftMoveTypeDefault : ILiftMoveType
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiftMoveTypeDefault? FbInstance;

	protected new ILiftMoveTypeDefault_SetValue? PocoInterface;

	public override ELiftMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiftMoveType.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILiftMoveTypeDefault_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiftMoveTypeDefault 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiftMoveTypeDefault_SetValue());
	}

	public static ILiftMoveTypeDefault Create(Aki.TDConfigMgr.Action.Fb.ILiftMoveTypeDefault? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiftMoveTypeDefault
		{
			FbInstance = instance
		};
	}

	public static ILiftMoveTypeDefault CreateFromSetValue(ILiftMoveTypeDefault_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiftMoveTypeDefault
		{
			PocoInterface = value
		};
	}

	public new ILiftMoveTypeDefault_SetValue ToSetValue()
	{
		return new ILiftMoveTypeDefault_SetValue
		{
			Type = Type
		};
	}
}
