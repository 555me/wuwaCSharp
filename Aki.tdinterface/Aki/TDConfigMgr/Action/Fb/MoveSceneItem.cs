using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class MoveSceneItem : ActionParams
{
	private IMoveSceneItem Instance;

	private Aki.TDConfigMgr.Action.IMoveSceneItemType _MoveConfigCache;

	private bool _MoveConfigInited;

	public virtual int EntityId => Instance.EntityId;

	public virtual bool? StopBeforeMove
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StopBeforeMove;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IMoveSceneItemType MoveConfig
	{
		get
		{
			if (_MoveConfigInited)
			{
				return _MoveConfigCache;
			}
			_MoveConfigInited = true;
			_MoveConfigCache = ActionReadHelper.ReadMoveSceneItem_MoveConfig(Instance);
			return _MoveConfigCache;
		}
	}

	public virtual bool? BypassClientResponse
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.BypassClientResponse;
		}
	}

	public static MoveSceneItem Create(IMoveSceneItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new MoveSceneItem
		{
			Instance = instance.Value
		};
	}
}
