using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEntitySplineMoveTarget : ISplineMoveTargetType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEntitySplineMoveTarget? FbInstance;

	protected new IEntitySplineMoveTarget_SetValue? PocoInterface;

	public override ESplineMoveTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineMoveTargetType.Entity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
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

	public virtual ISplineMoveDriveMode? MoveDriveMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveDriveMode;
			}
			return PocoInterface?.MoveDriveMode;
		}
		set
		{
			GetOrCreatePoco().MoveDriveMode = value;
		}
	}

	private IEntitySplineMoveTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntitySplineMoveTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntitySplineMoveTarget_SetValue());
	}

	public static IEntitySplineMoveTarget Create(Aki.TDConfigMgr.Action.Fb.IEntitySplineMoveTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntitySplineMoveTarget
		{
			FbInstance = instance
		};
	}

	public static IEntitySplineMoveTarget CreateFromSetValue(IEntitySplineMoveTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntitySplineMoveTarget
		{
			PocoInterface = value
		};
	}

	public new IEntitySplineMoveTarget_SetValue ToSetValue()
	{
		return new IEntitySplineMoveTarget_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			MoveDriveMode = MoveDriveMode
		};
	}
}
