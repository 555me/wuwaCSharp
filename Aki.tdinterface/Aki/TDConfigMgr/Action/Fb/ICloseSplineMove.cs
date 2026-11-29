using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICloseSplineMove : ISplineMoveConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICloseSplineMove Instance;

	private Aki.TDConfigMgr.Action.ITargetEntityType _TargetCache;

	private bool _TargetInited;

	public override ESplineMoveConfigType Type => (ESplineMoveConfigType)Instance.Type;

	public override Aki.TDConfigMgr.Action.ITargetEntityType Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadICloseSplineMove_Target(Instance);
			return _TargetCache;
		}
	}

	public override int SplineEntityId => Instance.SplineEntityId;

	public static ICloseSplineMove Create(Aki.UniverseEditor.Interface.Fbs.Action.ICloseSplineMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICloseSplineMove
		{
			Instance = instance.Value
		};
	}
}
