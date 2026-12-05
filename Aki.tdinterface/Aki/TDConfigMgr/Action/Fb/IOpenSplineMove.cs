using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOpenSplineMove : ISplineMoveConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOpenSplineMove Instance;

	private Aki.TDConfigMgr.Action.ITargetEntityType _TargetCache;

	private bool _TargetInited;

	private Aki.TDConfigMgr.Action.ISplineMovePattern _PatternCache;

	private bool _PatternInited;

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
			_TargetCache = ActionReadHelper.ReadIOpenSplineMove_Target(Instance);
			return _TargetCache;
		}
	}

	public override int SplineEntityId => Instance.SplineEntityId;

	public virtual Aki.TDConfigMgr.Action.ISplineMovePattern Pattern
	{
		get
		{
			if (_PatternInited)
			{
				return _PatternCache;
			}
			_PatternInited = true;
			_PatternCache = ActionReadHelper.ReadIOpenSplineMove_Pattern(Instance);
			return _PatternCache;
		}
	}

	public static IOpenSplineMove Create(Aki.UniverseEditor.Interface.Fbs.Action.IOpenSplineMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOpenSplineMove
		{
			Instance = instance.Value
		};
	}
}
