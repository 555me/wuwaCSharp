using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVillageInfrTreeProcess : IVillageInfrBuildOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVillageInfrTreeProcess Instance;

	public override EVillageInfrBuildType Type => (EVillageInfrBuildType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IVillageInfrTreeProcess Create(Aki.UniverseEditor.Interface.Fbs.Action.IVillageInfrTreeProcess? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVillageInfrTreeProcess
		{
			Instance = instance.Value
		};
	}
}
