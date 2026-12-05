using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneItemNewSplineMoveTarget : INewSplineMoveTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneItemNewSplineMoveTarget Instance;

	public override ENewSplineMoveTargetType Type => (ENewSplineMoveTargetType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual bool? IsLookDir
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsLookDir;
		}
	}

	public static ISceneItemNewSplineMoveTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneItemNewSplineMoveTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneItemNewSplineMoveTarget
		{
			Instance = instance.Value
		};
	}
}
