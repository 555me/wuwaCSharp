using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISlashTowerPrefabConfig : ICreatePrefabConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISlashTowerPrefabConfig Instance;

	public override ECreatePrefabType Type => (ECreatePrefabType)Instance.Type;

	public virtual int Index => Instance.Index;

	public static ISlashTowerPrefabConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISlashTowerPrefabConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISlashTowerPrefabConfig
		{
			Instance = instance.Value
		};
	}
}
