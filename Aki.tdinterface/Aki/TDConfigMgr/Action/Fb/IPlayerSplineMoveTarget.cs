using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayerSplineMoveTarget : ISplineMoveTargetType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayerSplineMoveTarget Instance;

	private IThreeStageSplineMoveMontage? _CustomMoveMontageCache;

	private bool _CustomMoveMontageInited;

	public override ESplineMoveTargetType Type => (ESplineMoveTargetType)Instance.Type;

	public virtual IThreeStageSplineMoveMontage? CustomMoveMontage
	{
		get
		{
			if (_CustomMoveMontageInited)
			{
				return _CustomMoveMontageCache;
			}
			_CustomMoveMontageInited = true;
			_CustomMoveMontageCache = IThreeStageSplineMoveMontage.Create(Instance.CustomMoveMontage);
			return _CustomMoveMontageCache;
		}
	}

	public static IPlayerSplineMoveTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayerSplineMoveTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerSplineMoveTarget
		{
			Instance = instance.Value
		};
	}
}
