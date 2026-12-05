using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFoxPushBox : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFoxPushBox? FbInstance;

	protected new IFoxPushBox_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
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

	public virtual int CollisionRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CollisionRadius;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CollisionRadius;
		}
		set
		{
			GetOrCreatePoco().CollisionRadius = value;
		}
	}

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual string? SendEntityEventOnSplineFinish
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SendEntityEventOnSplineFinish;
			}
			return PocoInterface?.SendEntityEventOnSplineFinish;
		}
		set
		{
			GetOrCreatePoco().SendEntityEventOnSplineFinish = value;
		}
	}

	private IFoxPushBox_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFoxPushBox 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFoxPushBox_SetValue());
	}

	public static IFoxPushBox Create(Aki.TDConfigMgr.Action.Fb.IFoxPushBox? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFoxPushBox
		{
			FbInstance = instance
		};
	}

	public static IFoxPushBox CreateFromSetValue(IFoxPushBox_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFoxPushBox
		{
			PocoInterface = value
		};
	}

	public new IFoxPushBox_SetValue ToSetValue()
	{
		return new IFoxPushBox_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			CollisionRadius = CollisionRadius,
			SplineEntityId = SplineEntityId,
			SendEntityEventOnSplineFinish = SendEntityEventOnSplineFinish
		};
	}
}
