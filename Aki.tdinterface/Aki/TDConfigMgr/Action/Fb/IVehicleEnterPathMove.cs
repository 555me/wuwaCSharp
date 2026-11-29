using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVehicleEnterPathMove : IVehicleControlType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVehicleEnterPathMove Instance;

	private IVehicleCruisingParams? _ControlParamsCache;

	private bool _ControlParamsInited;

	private Aki.TDConfigMgr.Action.ISplineMovePattern _PatternCache;

	private bool _PatternInited;

	public override EVehicleControlType Type => (EVehicleControlType)Instance.Type;

	public virtual IVehicleCruisingParams ControlParams
	{
		get
		{
			if (_ControlParamsInited)
			{
				return _ControlParamsCache;
			}
			_ControlParamsInited = true;
			_ControlParamsCache = IVehicleCruisingParams.Create(Instance.ControlParams);
			return _ControlParamsCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ISplineMovePattern Pattern
	{
		get
		{
			if (_PatternInited)
			{
				return _PatternCache;
			}
			_PatternInited = true;
			_PatternCache = ActionReadHelper.ReadIVehicleEnterPathMove_Pattern(Instance);
			return _PatternCache;
		}
	}

	public static IVehicleEnterPathMove Create(Aki.UniverseEditor.Interface.Fbs.Action.IVehicleEnterPathMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleEnterPathMove
		{
			Instance = instance.Value
		};
	}
}
