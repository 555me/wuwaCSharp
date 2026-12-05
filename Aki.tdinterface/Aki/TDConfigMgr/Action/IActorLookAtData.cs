using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorLookAtData
{
	protected Aki.TDConfigMgr.Action.Fb.IActorLookAtData? FbInstance;

	protected IActorLookAtData_SetValue? PocoInterface;

	public virtual EActorLookAtMode Type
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

	private IActorLookAtData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorLookAtData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorLookAtData_SetValue());
	}

	public static IActorLookAtData Create(Aki.TDConfigMgr.Action.Fb.IActorLookAtData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorLookAtData
		{
			FbInstance = instance
		};
	}

	public static IActorLookAtData CreateFromSetValue(IActorLookAtData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorLookAtData
		{
			PocoInterface = value
		};
	}

	public IActorLookAtData_SetValue ToSetValue()
	{
		return new IActorLookAtData_SetValue
		{
			Type = Type
		};
	}
}
