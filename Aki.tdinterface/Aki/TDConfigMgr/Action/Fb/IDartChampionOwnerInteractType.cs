using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDartChampionOwnerInteractType : IDartInteractTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDartChampionOwnerInteractType Instance;

	public override EDartInteractType Type => (EDartInteractType)Instance.Type;

	public virtual int CompetitorId => Instance.CompetitorId;

	public static IDartChampionOwnerInteractType Create(Aki.UniverseEditor.Interface.Fbs.Action.IDartChampionOwnerInteractType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDartChampionOwnerInteractType
		{
			Instance = instance.Value
		};
	}
}
