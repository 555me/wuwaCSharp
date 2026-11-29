using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISharingVehicleFeature : IVehicleFeature
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISharingVehicleFeature Instance;

	public override EVehicleFeatureFlag Type => (EVehicleFeatureFlag)Instance.Type;

	public virtual EAffectionDegreeSourceType? AffectionDegreeSourceType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EAffectionDegreeSourceType)Instance.AffectionDegreeSourceType;
		}
	}

	public static ISharingVehicleFeature Create(Aki.UniverseEditor.Interface.Fbs.Component.ISharingVehicleFeature? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISharingVehicleFeature
		{
			Instance = instance.Value
		};
	}
}
