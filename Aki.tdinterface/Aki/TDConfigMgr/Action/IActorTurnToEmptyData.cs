using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorTurnToEmptyData : IActorTurnToData
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorTurnToEmptyData? FbInstance;

	protected new IActorTurnToEmptyData_SetValue? PocoInterface;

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

	private IActorTurnToEmptyData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorTurnToEmptyData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorTurnToEmptyData_SetValue());
	}

	public static IActorTurnToEmptyData Create(Aki.TDConfigMgr.Action.Fb.IActorTurnToEmptyData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorTurnToEmptyData
		{
			FbInstance = instance
		};
	}

	public static IActorTurnToEmptyData CreateFromSetValue(IActorTurnToEmptyData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorTurnToEmptyData
		{
			PocoInterface = value
		};
	}

	public new IActorTurnToEmptyData_SetValue ToSetValue()
	{
		return new IActorTurnToEmptyData_SetValue
		{
			Type = Type
		};
	}
}
