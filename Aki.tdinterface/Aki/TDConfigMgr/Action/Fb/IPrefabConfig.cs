using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPrefabConfig : ICreatePrefabConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPrefabConfig Instance;

	public override ECreatePrefabType Type => (ECreatePrefabType)Instance.Type;

	public virtual int PrefabId => Instance.PrefabId;

	public static IPrefabConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPrefabConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPrefabConfig
		{
			Instance = instance.Value
		};
	}
}
