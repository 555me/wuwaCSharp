using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiftMoveTypeCircular : ILiftMoveType
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiftMoveTypeCircular? FbInstance;

	protected new ILiftMoveTypeCircular_SetValue? PocoInterface;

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

	private ILiftMoveTypeCircular_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiftMoveTypeCircular 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiftMoveTypeCircular_SetValue());
	}

	public static ILiftMoveTypeCircular Create(Aki.TDConfigMgr.Action.Fb.ILiftMoveTypeCircular? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiftMoveTypeCircular
		{
			FbInstance = instance
		};
	}

	public static ILiftMoveTypeCircular CreateFromSetValue(ILiftMoveTypeCircular_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiftMoveTypeCircular
		{
			PocoInterface = value
		};
	}

	public new ILiftMoveTypeCircular_SetValue ToSetValue()
	{
		return new ILiftMoveTypeCircular_SetValue
		{
			Type = Type
		};
	}
}
