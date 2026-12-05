using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBattleVehicleFeature : IVehicleFeature
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBattleVehicleFeature Instance;

	public override EVehicleFeatureFlag Type => (EVehicleFeatureFlag)Instance.Type;

	public static IBattleVehicleFeature Create(Aki.UniverseEditor.Interface.Fbs.Component.IBattleVehicleFeature? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBattleVehicleFeature
		{
			Instance = instance.Value
		};
	}
}
