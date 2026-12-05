using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorLookAtEmptyData : IActorLookAtLockable
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorLookAtEmptyData? FbInstance;

	protected new IActorLookAtEmptyData_SetValue? PocoInterface;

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

	private IActorLookAtEmptyData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorLookAtEmptyData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorLookAtEmptyData_SetValue());
	}

	public static IActorLookAtEmptyData Create(Aki.TDConfigMgr.Action.Fb.IActorLookAtEmptyData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorLookAtEmptyData
		{
			FbInstance = instance
		};
	}

	public static IActorLookAtEmptyData CreateFromSetValue(IActorLookAtEmptyData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorLookAtEmptyData
		{
			PocoInterface = value
		};
	}

	public new IActorLookAtEmptyData_SetValue ToSetValue()
	{
		return new IActorLookAtEmptyData_SetValue
		{
			Type = Type,
			Lock = Lock
		};
	}
}
