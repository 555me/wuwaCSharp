using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICreatePrefabConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICreatePrefabConfig Instance;

	public virtual ECreatePrefabType Type => (ECreatePrefabType)Instance.Type;

	public static ICreatePrefabConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ICreatePrefabConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICreatePrefabConfig
		{
			Instance = instance.Value
		};
	}
}
