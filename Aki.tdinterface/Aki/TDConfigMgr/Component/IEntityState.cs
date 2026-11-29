using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityState
{
	protected Aki.TDConfigMgr.Component.Fb.IEntityState? FbInstance;

	protected IEntityState_SetValue? PocoInterface;

	public virtual string Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	private IEntityState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityState_SetValue());
	}

	public static IEntityState Create(Aki.TDConfigMgr.Component.Fb.IEntityState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityState
		{
			FbInstance = instance
		};
	}

	public static IEntityState CreateFromSetValue(IEntityState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityState
		{
			PocoInterface = value
		};
	}

	public IEntityState_SetValue ToSetValue()
	{
		return new IEntityState_SetValue
		{
			Type = Type,
			State = State
		};
	}
}
