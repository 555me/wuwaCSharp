using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMechStuntClimbFly : IMechStuntConfigType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMechStuntClimbFly? FbInstance;

	protected new IMechStuntClimbFly_SetValue? PocoInterface;

	public override EMechStuntType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMechStuntType.Dive;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMechStuntClimbFly_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechStuntClimbFly 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechStuntClimbFly_SetValue());
	}

	public static IMechStuntClimbFly Create(Aki.TDConfigMgr.Action.Fb.IMechStuntClimbFly? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechStuntClimbFly
		{
			FbInstance = instance
		};
	}

	public static IMechStuntClimbFly CreateFromSetValue(IMechStuntClimbFly_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechStuntClimbFly
		{
			PocoInterface = value
		};
	}

	public new IMechStuntClimbFly_SetValue ToSetValue()
	{
		return new IMechStuntClimbFly_SetValue
		{
			Type = Type
		};
	}
}
