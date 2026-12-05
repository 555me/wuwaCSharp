using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeElementalBoxState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeElementalBoxState? FbInstance;

	protected ChangeElementalBoxState_SetValue? PocoInterface;

	public virtual IChangeElementalBoxStateTarget Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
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

	private ChangeElementalBoxState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeElementalBoxState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeElementalBoxState_SetValue());
	}

	public static ChangeElementalBoxState Create(Aki.TDConfigMgr.Action.Fb.ChangeElementalBoxState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeElementalBoxState
		{
			FbInstance = instance
		};
	}

	public static ChangeElementalBoxState CreateFromSetValue(ChangeElementalBoxState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeElementalBoxState
		{
			PocoInterface = value
		};
	}

	public ChangeElementalBoxState_SetValue ToSetValue()
	{
		return new ChangeElementalBoxState_SetValue
		{
			Target = Target,
			State = State
		};
	}
}
