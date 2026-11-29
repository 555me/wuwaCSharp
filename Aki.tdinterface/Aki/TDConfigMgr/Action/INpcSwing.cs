using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcSwing : INpcLeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.INpcSwing? FbInstance;

	protected new INpcSwing_SetValue? PocoInterface;

	public override ENpcLeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcLeisureInteract.SitDown;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override bool? KeepState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepState;
			}
			return PocoInterface?.KeepState;
		}
		set
		{
			GetOrCreatePoco().KeepState = value;
		}
	}

	public virtual int TargetNpcId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetNpcId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetNpcId;
		}
		set
		{
			GetOrCreatePoco().TargetNpcId = value;
		}
	}

	public virtual string SwingDa
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SwingDa;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SwingDa;
		}
		set
		{
			GetOrCreatePoco().SwingDa = value;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual bool? SkipSitDown
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkipSitDown;
			}
			return PocoInterface?.SkipSitDown;
		}
		set
		{
			GetOrCreatePoco().SkipSitDown = value;
		}
	}

	private INpcSwing_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcSwing 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcSwing_SetValue());
	}

	public static INpcSwing Create(Aki.TDConfigMgr.Action.Fb.INpcSwing? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcSwing
		{
			FbInstance = instance
		};
	}

	public static INpcSwing CreateFromSetValue(INpcSwing_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcSwing
		{
			PocoInterface = value
		};
	}

	public new INpcSwing_SetValue ToSetValue()
	{
		return new INpcSwing_SetValue
		{
			Type = Type,
			KeepState = KeepState,
			TargetNpcId = TargetNpcId,
			SwingDa = SwingDa,
			EntityId = EntityId,
			SkipSitDown = SkipSitDown
		};
	}
}
