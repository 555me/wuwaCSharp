using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TeleportDungeon : ActionParams
{
	private ITeleportDungeon Instance;

	private Aki.TDConfigMgr.Action.ITeleportTransitionType _TransitionOptionCache;

	private bool _TransitionOptionInited;

	public virtual int DungeonId => Instance.DungeonId;

	public virtual bool IsRegroup => Instance.IsRegroup;

	public virtual int? LocationEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.LocationEntityId;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ITeleportTransitionType TransitionOption
	{
		get
		{
			if (_TransitionOptionInited)
			{
				return _TransitionOptionCache;
			}
			_TransitionOptionInited = true;
			_TransitionOptionCache = ActionReadHelper.ReadTeleportDungeon_TransitionOption(Instance);
			return _TransitionOptionCache;
		}
	}

	public virtual bool? IsNeedSecondaryConfirmation
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsNeedSecondaryConfirmation;
		}
	}

	public virtual bool? UseLocationEntityGravity
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.UseLocationEntityGravity;
		}
	}

	public virtual bool? ContinueSave
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.ContinueSave;
		}
	}

	public virtual bool? IsBanMapSound
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.IsBanMapSound;
		}
	}

	public static TeleportDungeon Create(ITeleportDungeon? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TeleportDungeon
		{
			Instance = instance.Value
		};
	}
}
