using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRandomPrefabConfig : ICreatePrefabConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRandomPrefabConfig Instance;

	public override ECreatePrefabType Type => (ECreatePrefabType)Instance.Type;

	public virtual int RandomPrefabId => Instance.RandomPrefabId;

	public static IRandomPrefabConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IRandomPrefabConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRandomPrefabConfig
		{
			Instance = instance.Value
		};
	}
}
