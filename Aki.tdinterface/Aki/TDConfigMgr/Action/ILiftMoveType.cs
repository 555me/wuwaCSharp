using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiftMoveType
{
	protected Aki.TDConfigMgr.Action.Fb.ILiftMoveType? FbInstance;

	protected ILiftMoveType_SetValue? PocoInterface;

	public virtual ELiftMoveType Type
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

	private ILiftMoveType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiftMoveType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiftMoveType_SetValue());
	}

	public static ILiftMoveType Create(Aki.TDConfigMgr.Action.Fb.ILiftMoveType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiftMoveType
		{
			FbInstance = instance
		};
	}

	public static ILiftMoveType CreateFromSetValue(ILiftMoveType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiftMoveType
		{
			PocoInterface = value
		};
	}

	public ILiftMoveType_SetValue ToSetValue()
	{
		return new ILiftMoveType_SetValue
		{
			Type = Type
		};
	}
}
