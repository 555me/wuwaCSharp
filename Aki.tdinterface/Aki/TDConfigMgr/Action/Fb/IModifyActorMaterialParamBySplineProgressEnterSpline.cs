using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IModifyActorMaterialParamBySplineProgressEnterSpline : IModifyActorMaterialParamBySplineProgressConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IModifyActorMaterialParamBySplineProgressEnterSpline Instance;

	private Aki.TDConfigMgr.Action.IModifyActorMaterialParamBySplineProgressTarget _MoveTargetCache;

	private bool _MoveTargetInited;

	private List<IActorRefWithMaterialParam> _ActorRefsCache;

	private bool _ActorRefsInited;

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
			_MoveTargetCache = ActionReadHelper.ReadIModifyActorMaterialParamBySplineProgressEnterSpline_MoveTarget(Instance);
			return _MoveTargetCache;
		}
	}

	public override int SplineEntityId => Instance.SplineEntityId;

	public virtual List<IActorRefWithMaterialParam> ActorRefs
	{
		get
		{
			if (_ActorRefsInited)
			{
				return _ActorRefsCache;
			}
			_ActorRefsInited = true;
			int actorRefsLength = Instance.ActorRefsLength;
			_ActorRefsCache = new List<IActorRefWithMaterialParam>(actorRefsLength);
			for (int i = 0; i < actorRefsLength; i++)
			{
				_ActorRefsCache.Add(IActorRefWithMaterialParam.Create(Instance.ActorRefs(i)));
			}
			return _ActorRefsCache;
		}
	}

	public static IModifyActorMaterialParamBySplineProgressEnterSpline Create(Aki.UniverseEditor.Interface.Fbs.Action.IModifyActorMaterialParamBySplineProgressEnterSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IModifyActorMaterialParamBySplineProgressEnterSpline
		{
			Instance = instance.Value
		};
	}
}
