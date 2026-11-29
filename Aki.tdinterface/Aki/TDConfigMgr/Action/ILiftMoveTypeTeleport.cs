using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiftMoveTypeTeleport : ILiftMoveType
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiftMoveTypeTeleport? FbInstance;

	protected new ILiftMoveTypeTeleport_SetValue? PocoInterface;

	public override ELiftMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiftMoveType.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float StartTeleportOffsetDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartTeleportOffsetDistance;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.StartTeleportOffsetDistance;
		}
		set
		{
			GetOrCreatePoco().StartTeleportOffsetDistance = value;
		}
	}

	public virtual float EndTeleportOffsetDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndTeleportOffsetDistance;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.EndTeleportOffsetDistance;
		}
		set
		{
			GetOrCreatePoco().EndTeleportOffsetDistance = value;
		}
	}

	public virtual bool SendTeleportEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SendTeleportEvent;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.SendTeleportEvent;
		}
		set
		{
			GetOrCreatePoco().SendTeleportEvent = value;
		}
	}

	public virtual float TeleportStartEventOffsetDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TeleportStartEventOffsetDistance;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TeleportStartEventOffsetDistance;
		}
		set
		{
			GetOrCreatePoco().TeleportStartEventOffsetDistance = value;
		}
	}

	private ILiftMoveTypeTeleport_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiftMoveTypeTeleport 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiftMoveTypeTeleport_SetValue());
	}

	public static ILiftMoveTypeTeleport Create(Aki.TDConfigMgr.Action.Fb.ILiftMoveTypeTeleport? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiftMoveTypeTeleport
		{
			FbInstance = instance
		};
	}

	public static ILiftMoveTypeTeleport CreateFromSetValue(ILiftMoveTypeTeleport_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiftMoveTypeTeleport
		{
			PocoInterface = value
		};
	}

	public new ILiftMoveTypeTeleport_SetValue ToSetValue()
	{
		return new ILiftMoveTypeTeleport_SetValue
		{
			Type = Type,
			StartTeleportOffsetDistance = StartTeleportOffsetDistance,
			EndTeleportOffsetDistance = EndTeleportOffsetDistance,
			SendTeleportEvent = SendTeleportEvent,
			TeleportStartEventOffsetDistance = TeleportStartEventOffsetDistance
		};
	}
}
