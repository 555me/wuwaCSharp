using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorTurnToData
{
	protected Aki.TDConfigMgr.Action.Fb.IActorTurnToData? FbInstance;

	protected IActorTurnToData_SetValue? PocoInterface;

	public virtual EActorTurnToMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EActorTurnToMode.Talker;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IActorTurnToData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorTurnToData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorTurnToData_SetValue());
	}

	public static IActorTurnToData Create(Aki.TDConfigMgr.Action.Fb.IActorTurnToData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorTurnToData
		{
			FbInstance = instance
		};
	}

	public static IActorTurnToData CreateFromSetValue(IActorTurnToData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorTurnToData
		{
			PocoInterface = value
		};
	}

	public IActorTurnToData_SetValue ToSetValue()
	{
		return new IActorTurnToData_SetValue
		{
			Type = Type
		};
	}
}
