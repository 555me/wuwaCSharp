using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeLiftTarget : ActionParams
{
	private IChangeLiftTarget Instance;

	private Aki.TDConfigMgr.Action.ILiftMoveType _MoveTypeCache;

	private bool _MoveTypeInited;

	public virtual bool IsSelf => Instance.IsSelf;

	public virtual Aki.TDConfigMgr.Action.ILiftMoveType MoveType
	{
		get
		{
			if (_MoveTypeInited)
			{
				return _MoveTypeCache;
			}
			_MoveTypeInited = true;
			_MoveTypeCache = ActionReadHelper.ReadChangeLiftTarget_MoveType(Instance);
			return _MoveTypeCache;
		}
	}

	public virtual int? EntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EntityId;
		}
	}

	public virtual int Location => Instance.Location;

	public static ChangeLiftTarget Create(IChangeLiftTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeLiftTarget
		{
			Instance = instance.Value
		};
	}
}
