using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorTurnToTalkerData : IActorTurnToData
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorTurnToTalkerData? FbInstance;

	protected new IActorTurnToTalkerData_SetValue? PocoInterface;

	public override EActorTurnToMode Type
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

	private IActorTurnToTalkerData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorTurnToTalkerData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorTurnToTalkerData_SetValue());
	}

	public static IActorTurnToTalkerData Create(Aki.TDConfigMgr.Action.Fb.IActorTurnToTalkerData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorTurnToTalkerData
		{
			FbInstance = instance
		};
	}

	public static IActorTurnToTalkerData CreateFromSetValue(IActorTurnToTalkerData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorTurnToTalkerData
		{
			PocoInterface = value
		};
	}

	public new IActorTurnToTalkerData_SetValue ToSetValue()
	{
		return new IActorTurnToTalkerData_SetValue
		{
			Type = Type
		};
	}
}
