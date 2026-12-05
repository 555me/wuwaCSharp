using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetElementalBoxToTarget : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetElementalBoxToTarget? FbInstance;

	protected SetElementalBoxToTarget_SetValue? PocoInterface;

	public virtual int ElementalBoxId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ElementalBoxId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ElementalBoxId;
		}
		set
		{
			GetOrCreatePoco().ElementalBoxId = value;
		}
	}

	public virtual ITargetEntityType Target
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

	private SetElementalBoxToTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetElementalBoxToTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetElementalBoxToTarget_SetValue());
	}

	public static SetElementalBoxToTarget Create(Aki.TDConfigMgr.Action.Fb.SetElementalBoxToTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetElementalBoxToTarget
		{
			FbInstance = instance
		};
	}

	public static SetElementalBoxToTarget CreateFromSetValue(SetElementalBoxToTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetElementalBoxToTarget
		{
			PocoInterface = value
		};
	}

	public SetElementalBoxToTarget_SetValue ToSetValue()
	{
		return new SetElementalBoxToTarget_SetValue
		{
			ElementalBoxId = ElementalBoxId,
			Target = Target
		};
	}
}
