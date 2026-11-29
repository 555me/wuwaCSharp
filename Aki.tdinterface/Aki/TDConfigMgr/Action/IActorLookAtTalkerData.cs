using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorLookAtTalkerData : IActorLookAtLockable
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorLookAtTalkerData? FbInstance;

	protected new IActorLookAtTalkerData_SetValue? PocoInterface;

	public override EActorLookAtMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EActorLookAtMode.Talker;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override bool? Lock
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Lock;
			}
			return PocoInterface?.Lock;
		}
		set
		{
			GetOrCreatePoco().Lock = value;
		}
	}

	private IActorLookAtTalkerData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorLookAtTalkerData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorLookAtTalkerData_SetValue());
	}

	public static IActorLookAtTalkerData Create(Aki.TDConfigMgr.Action.Fb.IActorLookAtTalkerData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorLookAtTalkerData
		{
			FbInstance = instance
		};
	}

	public static IActorLookAtTalkerData CreateFromSetValue(IActorLookAtTalkerData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorLookAtTalkerData
		{
			PocoInterface = value
		};
	}

	public new IActorLookAtTalkerData_SetValue ToSetValue()
	{
		return new IActorLookAtTalkerData_SetValue
		{
			Type = Type,
			Lock = Lock
		};
	}
}
