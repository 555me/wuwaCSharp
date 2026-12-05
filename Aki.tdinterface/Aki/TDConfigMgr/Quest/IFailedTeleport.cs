using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IFailedTeleport
{
	protected Aki.TDConfigMgr.Quest.Fb.IFailedTeleport? FbInstance;

	protected IFailedTeleport_SetValue? PocoInterface;

	private PosA _PositionCache;

	private bool _PositionInited;

	public virtual PosA Position
	{
		get
		{
			if (_PositionInited)
			{
				return _PositionCache;
			}
			_PositionInited = true;
			if (FbInstance != null)
			{
				_PositionCache = PosA.Create(FbInstance.Position);
			}
			else
			{
				_PositionCache = PocoInterface?.Position;
			}
			return _PositionCache;
		}
		set
		{
			GetOrCreatePoco().Position = value;
			_PositionInited = false;
		}
	}

	public virtual int? PositionEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PositionEntityId;
			}
			return PocoInterface?.PositionEntityId;
		}
		set
		{
			GetOrCreatePoco().PositionEntityId = value;
		}
	}

	public virtual bool IsConfirm
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsConfirm;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsConfirm;
		}
		set
		{
			GetOrCreatePoco().IsConfirm = value;
		}
	}

	public virtual int ConfirmId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ConfirmId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ConfirmId;
		}
		set
		{
			GetOrCreatePoco().ConfirmId = value;
		}
	}

	public virtual ITeleportTransitionType? TransitionOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionOption;
			}
			return PocoInterface?.TransitionOption;
		}
		set
		{
			GetOrCreatePoco().TransitionOption = value;
		}
	}

	public virtual bool? GravityFlip
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GravityFlip;
			}
			return PocoInterface?.GravityFlip;
		}
		set
		{
			GetOrCreatePoco().GravityFlip = value;
		}
	}

	private IFailedTeleport_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFailedTeleport 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFailedTeleport_SetValue());
	}

	public static IFailedTeleport Create(Aki.TDConfigMgr.Quest.Fb.IFailedTeleport? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFailedTeleport
		{
			FbInstance = instance
		};
	}

	public static IFailedTeleport CreateFromSetValue(IFailedTeleport_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFailedTeleport
		{
			PocoInterface = value
		};
	}

	public IFailedTeleport_SetValue ToSetValue()
	{
		return new IFailedTeleport_SetValue
		{
			Position = Position,
			PositionEntityId = PositionEntityId,
			IsConfirm = IsConfirm,
			ConfirmId = ConfirmId,
			TransitionOption = TransitionOption,
			GravityFlip = GravityFlip
		};
	}
}
