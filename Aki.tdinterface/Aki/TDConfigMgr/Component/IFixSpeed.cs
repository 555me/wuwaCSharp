using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFixSpeed : IConveyorBeltMove
{
	protected new Aki.TDConfigMgr.Component.Fb.IFixSpeed? FbInstance;

	protected new IFixSpeed_SetValue? PocoInterface;

	public override EConveyorBeltMoveType Type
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

	public virtual int Speed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Speed;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Speed;
		}
		set
		{
			GetOrCreatePoco().Speed = value;
		}
	}

	private IFixSpeed_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFixSpeed 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFixSpeed_SetValue());
	}

	public static IFixSpeed Create(Aki.TDConfigMgr.Component.Fb.IFixSpeed? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFixSpeed
		{
			FbInstance = instance
		};
	}

	public static IFixSpeed CreateFromSetValue(IFixSpeed_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFixSpeed
		{
			PocoInterface = value
		};
	}

	public new IFixSpeed_SetValue ToSetValue()
	{
		return new IFixSpeed_SetValue
		{
			Type = Type,
			Speed = Speed
		};
	}
}
