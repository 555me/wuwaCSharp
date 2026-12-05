using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRoleTowerPrefabConfig : ICreatePrefabConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRoleTowerPrefabConfig Instance;

	public override ECreatePrefabType Type => (ECreatePrefabType)Instance.Type;

	public static IRoleTowerPrefabConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IRoleTowerPrefabConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleTowerPrefabConfig
		{
			Instance = instance.Value
		};
	}
}
