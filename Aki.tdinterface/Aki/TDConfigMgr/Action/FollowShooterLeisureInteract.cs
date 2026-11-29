using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class FollowShooterLeisureInteract : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FollowShooterLeisureInteract? FbInstance;

	protected FollowShooterLeisureInteract_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual IFollowShooterLeisureInteractType InteractType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InteractType;
			}
			return PocoInterface?.InteractType;
		}
		set
		{
			GetOrCreatePoco().InteractType = value;
		}
	}

	private FollowShooterLeisureInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FollowShooterLeisureInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FollowShooterLeisureInteract_SetValue());
	}

	public static FollowShooterLeisureInteract Create(Aki.TDConfigMgr.Action.Fb.FollowShooterLeisureInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FollowShooterLeisureInteract
		{
			FbInstance = instance
		};
	}

	public static FollowShooterLeisureInteract CreateFromSetValue(FollowShooterLeisureInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FollowShooterLeisureInteract
		{
			PocoInterface = value
		};
	}

	public FollowShooterLeisureInteract_SetValue ToSetValue()
	{
		return new FollowShooterLeisureInteract_SetValue
		{
			Id = Id,
			InteractType = InteractType
		};
	}
}
