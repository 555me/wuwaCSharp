using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRemovePreloadFightDataTable : IRemovePreloadResourceCharacterType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRemovePreloadFightDataTable Instance;

	public override ERemovePreloadResourceObjectType Type => (ERemovePreloadResourceObjectType)Instance.Type;

	public virtual ECharacterDtLoadType LoadType => (ECharacterDtLoadType)Instance.LoadType;

	public static IRemovePreloadFightDataTable Create(Aki.UniverseEditor.Interface.Fbs.Action.IRemovePreloadFightDataTable? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRemovePreloadFightDataTable
		{
			Instance = instance.Value
		};
	}
}
