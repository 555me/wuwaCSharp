using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMovementVehicleFeature : IVehicleFeature
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMovementVehicleFeature Instance;

	private IMovementPerformConfig? _MovePerformConfigCache;

	private bool _MovePerformConfigInited;

	public override EVehicleFeatureFlag Type => (EVehicleFeatureFlag)Instance.Type;

	public virtual int? MoveSpline
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.MoveSpline;
		}
	}

	public virtual IMovementPerformConfig? MovePerformConfig
	{
		get
		{
			if (_MovePerformConfigInited)
			{
				return _MovePerformConfigCache;
			}
			_MovePerformConfigInited = true;
			_MovePerformConfigCache = IMovementPerformConfig.Create(Instance.MovePerformConfig);
			return _MovePerformConfigCache;
		}
	}

	public static IMovementVehicleFeature Create(Aki.UniverseEditor.Interface.Fbs.Component.IMovementVehicleFeature? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMovementVehicleFeature
		{
			Instance = instance.Value
		};
	}
}
