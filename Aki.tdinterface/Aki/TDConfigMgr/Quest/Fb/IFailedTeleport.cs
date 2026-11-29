using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IFailedTeleport
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IFailedTeleport Instance;

	private Aki.TDConfigMgr.Action.Fb.PosA? _PositionCache;

	private bool _PositionInited;

	private Aki.TDConfigMgr.Action.ITeleportTransitionType _TransitionOptionCache;

	private bool _TransitionOptionInited;

	public virtual Aki.TDConfigMgr.Action.Fb.PosA Position
	{
		get
		{
			if (_PositionInited)
			{
				return _PositionCache;
			}
			_PositionInited = true;
			_PositionCache = Aki.TDConfigMgr.Action.Fb.PosA.Create(Instance.Position);
			return _PositionCache;
		}
	}

	public virtual int? PositionEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PositionEntityId;
		}
	}

	public virtual bool IsConfirm => Instance.IsConfirm;

	public virtual int ConfirmId => Instance.ConfirmId;

	public virtual Aki.TDConfigMgr.Action.ITeleportTransitionType TransitionOption
	{
		get
		{
			if (_TransitionOptionInited)
			{
				return _TransitionOptionCache;
			}
			_TransitionOptionInited = true;
			_TransitionOptionCache = QuestReadHelper.ReadIFailedTeleport_TransitionOption(Instance);
			return _TransitionOptionCache;
		}
	}

	public virtual bool? GravityFlip
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.GravityFlip;
		}
	}

	public static IFailedTeleport Create(Aki.UniverseEditor.Interface.Fbs.Quest.IFailedTeleport? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFailedTeleport
		{
			Instance = instance.Value
		};
	}
}
