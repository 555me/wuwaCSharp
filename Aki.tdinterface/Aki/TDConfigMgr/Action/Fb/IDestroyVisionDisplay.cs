using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDestroyVisionDisplay : IDestroyDynamicEntitiesType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDestroyVisionDisplay Instance;

	public override EDynamicEntityType Type => (EDynamicEntityType)Instance.Type;

	public static IDestroyVisionDisplay Create(Aki.UniverseEditor.Interface.Fbs.Action.IDestroyVisionDisplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDestroyVisionDisplay
		{
			Instance = instance.Value
		};
	}
}
