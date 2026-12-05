using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRoguePrefabConfig : ICreatePrefabConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRoguePrefabConfig Instance;

	public override ECreatePrefabType Type => (ECreatePrefabType)Instance.Type;

	public virtual int Index => Instance.Index;

	public static IRoguePrefabConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IRoguePrefabConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoguePrefabConfig
		{
			Instance = instance.Value
		};
	}
}
