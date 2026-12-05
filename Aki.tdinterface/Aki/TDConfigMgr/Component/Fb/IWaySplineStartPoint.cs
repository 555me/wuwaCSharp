using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWaySplineStartPoint : IWaySplinePointType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWaySplineStartPoint Instance;

	private IVehicleGenerationConfig? _GenerationConfigCache;

	private bool _GenerationConfigInited;

	public override EWaySplinePointType Type => (EWaySplinePointType)Instance.Type;

	public virtual IVehicleGenerationConfig? GenerationConfig
	{
		get
		{
			if (_GenerationConfigInited)
			{
				return _GenerationConfigCache;
			}
			_GenerationConfigInited = true;
			_GenerationConfigCache = IVehicleGenerationConfig.Create(Instance.GenerationConfig);
			return _GenerationConfigCache;
		}
	}

	public static IWaySplineStartPoint Create(Aki.UniverseEditor.Interface.Fbs.Component.IWaySplineStartPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWaySplineStartPoint
		{
			Instance = instance.Value
		};
	}
}
