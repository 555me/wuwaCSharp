using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITowerDungeonPrefabConfig : ICreatePrefabConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITowerDungeonPrefabConfig Instance;

	public override ECreatePrefabType Type => (ECreatePrefabType)Instance.Type;

	public virtual int Index => Instance.Index;

	public static ITowerDungeonPrefabConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ITowerDungeonPrefabConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITowerDungeonPrefabConfig
		{
			Instance = instance.Value
		};
	}
}
