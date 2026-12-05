using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBuildingBlockFoundation : IItemFoundationType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBuildingBlockFoundation Instance;

	public override EItemFoundation Type => (EItemFoundation)Instance.Type;

	public static IBuildingBlockFoundation Create(Aki.UniverseEditor.Interface.Fbs.Component.IBuildingBlockFoundation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBuildingBlockFoundation
		{
			Instance = instance.Value
		};
	}
}
