using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EntityTurnTo : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EntityTurnTo? FbInstance;

	protected EntityTurnTo_SetValue? PocoInterface;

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

	public virtual IActorTurnToData Target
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

	public virtual bool? UseLookAtForSmallAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UseLookAtForSmallAngle;
			}
			return PocoInterface?.UseLookAtForSmallAngle;
		}
		set
		{
			GetOrCreatePoco().UseLookAtForSmallAngle = value;
		}
	}

	private EntityTurnTo_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EntityTurnTo 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EntityTurnTo_SetValue());
	}

	public static EntityTurnTo Create(Aki.TDConfigMgr.Action.Fb.EntityTurnTo? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EntityTurnTo
		{
			FbInstance = instance
		};
	}

	public static EntityTurnTo CreateFromSetValue(EntityTurnTo_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EntityTurnTo
		{
			PocoInterface = value
		};
	}

	public EntityTurnTo_SetValue ToSetValue()
	{
		return new EntityTurnTo_SetValue
		{
			EntityId = EntityId,
			Target = Target,
			UseLookAtForSmallAngle = UseLookAtForSmallAngle
		};
	}
}
