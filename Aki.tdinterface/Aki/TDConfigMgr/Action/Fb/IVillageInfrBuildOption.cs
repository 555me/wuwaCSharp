using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVillageInfrBuildOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVillageInfrBuildOption Instance;

	public virtual EVillageInfrBuildType Type => (EVillageInfrBuildType)Instance.Type;

	public static IVillageInfrBuildOption Create(Aki.UniverseEditor.Interface.Fbs.Action.IVillageInfrBuildOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVillageInfrBuildOption
		{
			Instance = instance.Value
		};
	}
}
