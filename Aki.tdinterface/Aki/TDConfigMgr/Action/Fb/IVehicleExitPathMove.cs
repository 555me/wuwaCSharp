using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVehicleExitPathMove : IVehicleControlType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVehicleExitPathMove Instance;

	private Aki.TDConfigMgr.Action.ICloseSplineMovePattern _PatternCache;

	private bool _PatternInited;

	public override EVehicleControlType Type => (EVehicleControlType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.ICloseSplineMovePattern Pattern
	{
		get
		{
			if (_PatternInited)
			{
				return _PatternCache;
			}
			_PatternInited = true;
			_PatternCache = ActionReadHelper.ReadIVehicleExitPathMove_Pattern(Instance);
			return _PatternCache;
		}
	}

	public static IVehicleExitPathMove Create(Aki.UniverseEditor.Interface.Fbs.Action.IVehicleExitPathMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleExitPathMove
		{
			Instance = instance.Value
		};
	}
}
