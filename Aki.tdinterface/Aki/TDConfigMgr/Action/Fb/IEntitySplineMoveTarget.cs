using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEntitySplineMoveTarget : ISplineMoveTargetType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEntitySplineMoveTarget Instance;

	private Aki.TDConfigMgr.Action.ISplineMoveDriveMode _MoveDriveModeCache;

	private bool _MoveDriveModeInited;

	public override ESplineMoveTargetType Type => (ESplineMoveTargetType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual Aki.TDConfigMgr.Action.ISplineMoveDriveMode MoveDriveMode
	{
		get
		{
			if (_MoveDriveModeInited)
			{
				return _MoveDriveModeCache;
			}
			_MoveDriveModeInited = true;
			_MoveDriveModeCache = ActionReadHelper.ReadIEntitySplineMoveTarget_MoveDriveMode(Instance);
			return _MoveDriveModeCache;
		}
	}

	public static IEntitySplineMoveTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IEntitySplineMoveTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntitySplineMoveTarget
		{
			Instance = instance.Value
		};
	}
}
