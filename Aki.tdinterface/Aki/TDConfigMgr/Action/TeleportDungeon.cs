using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TeleportDungeon : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TeleportDungeon? FbInstance;

	protected TeleportDungeon_SetValue? PocoInterface;

	public virtual int DungeonId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DungeonId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DungeonId;
		}
		set
		{
			GetOrCreatePoco().DungeonId = value;
		}
	}

	public virtual bool IsRegroup
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsRegroup;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsRegroup;
		}
		set
		{
			GetOrCreatePoco().IsRegroup = value;
		}
	}

	public virtual int? LocationEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LocationEntityId;
			}
			return PocoInterface?.LocationEntityId;
		}
		set
		{
			GetOrCreatePoco().LocationEntityId = value;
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

	public virtual bool? IsNeedSecondaryConfirmation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsNeedSecondaryConfirmation;
			}
			return PocoInterface?.IsNeedSecondaryConfirmation;
		}
		set
		{
			GetOrCreatePoco().IsNeedSecondaryConfirmation = value;
		}
	}

	public virtual bool? UseLocationEntityGravity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UseLocationEntityGravity;
			}
			return PocoInterface?.UseLocationEntityGravity;
		}
		set
		{
			GetOrCreatePoco().UseLocationEntityGravity = value;
		}
	}

	public virtual bool? ContinueSave
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ContinueSave;
			}
			return PocoInterface?.ContinueSave;
		}
		set
		{
			GetOrCreatePoco().ContinueSave = value;
		}
	}

	public virtual bool? IsBanMapSound
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsBanMapSound;
			}
			return PocoInterface?.IsBanMapSound;
		}
		set
		{
			GetOrCreatePoco().IsBanMapSound = value;
		}
	}

	private TeleportDungeon_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TeleportDungeon 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TeleportDungeon_SetValue());
	}

	public static TeleportDungeon Create(Aki.TDConfigMgr.Action.Fb.TeleportDungeon? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TeleportDungeon
		{
			FbInstance = instance
		};
	}

	public static TeleportDungeon CreateFromSetValue(TeleportDungeon_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TeleportDungeon
		{
			PocoInterface = value
		};
	}

	public TeleportDungeon_SetValue ToSetValue()
	{
		return new TeleportDungeon_SetValue
		{
			DungeonId = DungeonId,
			IsRegroup = IsRegroup,
			LocationEntityId = LocationEntityId,
			TransitionOption = TransitionOption,
			IsNeedSecondaryConfirmation = IsNeedSecondaryConfirmation,
			UseLocationEntityGravity = UseLocationEntityGravity,
			ContinueSave = ContinueSave,
			IsBanMapSound = IsBanMapSound
		};
	}
}
