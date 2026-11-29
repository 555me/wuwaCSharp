using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMoveToEntity : IMoveSceneItemType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMoveToEntity Instance;

	private Aki.TDConfigMgr.Action.ISceneItemMoveMotionType _MoveMotionCache;

	private bool _MoveMotionInited;

	public override EMoveSceneItemType Type => (EMoveSceneItemType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual Aki.TDConfigMgr.Action.ISceneItemMoveMotionType MoveMotion
	{
		get
		{
			if (_MoveMotionInited)
			{
				return _MoveMotionCache;
			}
			_MoveMotionInited = true;
			_MoveMotionCache = ActionReadHelper.ReadIMoveToEntity_MoveMotion(Instance);
			return _MoveMotionCache;
		}
	}

	public static IMoveToEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.IMoveToEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMoveToEntity
		{
			Instance = instance.Value
		};
	}
}
