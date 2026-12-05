using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IModifyActorMaterialParamBySplineProgressExitSpline : IModifyActorMaterialParamBySplineProgressConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IModifyActorMaterialParamBySplineProgressExitSpline Instance;

	private Aki.TDConfigMgr.Action.IModifyActorMaterialParamBySplineProgressTarget _MoveTargetCache;

	private bool _MoveTargetInited;

	public override EModifyActorMaterialParamBySplineProgressType Type => (EModifyActorMaterialParamBySplineProgressType)Instance.Type;

	public override Aki.TDConfigMgr.Action.IModifyActorMaterialParamBySplineProgressTarget MoveTarget
	{
		get
		{
			if (_MoveTargetInited)
			{
				return _MoveTargetCache;
			}
			_MoveTargetInited = true;
			_MoveTargetCache = ActionReadHelper.ReadIModifyActorMaterialParamBySplineProgressExitSpline_MoveTarget(Instance);
			return _MoveTargetCache;
		}
	}

	public override int SplineEntityId => Instance.SplineEntityId;

	public static IModifyActorMaterialParamBySplineProgressExitSpline Create(Aki.UniverseEditor.Interface.Fbs.Action.IModifyActorMaterialParamBySplineProgressExitSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IModifyActorMaterialParamBySplineProgressExitSpline
		{
			Instance = instance.Value
		};
	}
}
