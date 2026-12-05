using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVillageInfrVillageLevel : IVillageInfrBuildOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVillageInfrVillageLevel Instance;

	public override EVillageInfrBuildType Type => (EVillageInfrBuildType)Instance.Type;

	public virtual int Level => Instance.Level;

	public static IVillageInfrVillageLevel Create(Aki.UniverseEditor.Interface.Fbs.Action.IVillageInfrVillageLevel? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVillageInfrVillageLevel
		{
			Instance = instance.Value
		};
	}
}
