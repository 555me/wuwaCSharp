using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMechStuntLevelFly : IMechStuntConfigType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMechStuntLevelFly? FbInstance;

	protected new IMechStuntLevelFly_SetValue? PocoInterface;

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

	private IMechStuntLevelFly_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechStuntLevelFly 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechStuntLevelFly_SetValue());
	}

	public static IMechStuntLevelFly Create(Aki.TDConfigMgr.Action.Fb.IMechStuntLevelFly? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechStuntLevelFly
		{
			FbInstance = instance
		};
	}

	public static IMechStuntLevelFly CreateFromSetValue(IMechStuntLevelFly_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechStuntLevelFly
		{
			PocoInterface = value
		};
	}

	public new IMechStuntLevelFly_SetValue ToSetValue()
	{
		return new IMechStuntLevelFly_SetValue
		{
			Type = Type
		};
	}
}
