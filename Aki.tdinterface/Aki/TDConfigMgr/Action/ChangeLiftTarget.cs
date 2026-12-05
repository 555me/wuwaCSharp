using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeLiftTarget : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeLiftTarget? FbInstance;

	protected ChangeLiftTarget_SetValue? PocoInterface;

	public virtual bool IsSelf
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsSelf;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsSelf;
		}
		set
		{
			GetOrCreatePoco().IsSelf = value;
		}
	}

	public virtual ILiftMoveType? MoveType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveType;
			}
			return PocoInterface?.MoveType;
		}
		set
		{
			GetOrCreatePoco().MoveType = value;
		}
	}

	public virtual int? EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			return PocoInterface?.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual int Location
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Location;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Location;
		}
		set
		{
			GetOrCreatePoco().Location = value;
		}
	}

	private ChangeLiftTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeLiftTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeLiftTarget_SetValue());
	}

	public static ChangeLiftTarget Create(Aki.TDConfigMgr.Action.Fb.ChangeLiftTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeLiftTarget
		{
			FbInstance = instance
		};
	}

	public static ChangeLiftTarget CreateFromSetValue(ChangeLiftTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeLiftTarget
		{
			PocoInterface = value
		};
	}

	public ChangeLiftTarget_SetValue ToSetValue()
	{
		return new ChangeLiftTarget_SetValue
		{
			IsSelf = IsSelf,
			MoveType = MoveType,
			EntityId = EntityId,
			Location = Location
		};
	}
}
