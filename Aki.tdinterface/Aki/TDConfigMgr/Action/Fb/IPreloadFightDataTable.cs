using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPreloadFightDataTable : IPreloadCharacterType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPreloadFightDataTable Instance;

	public override EPreloadObjectType Type => (EPreloadObjectType)Instance.Type;

	public virtual ECharacterDtLoadType LoadType => (ECharacterDtLoadType)Instance.LoadType;

	public static IPreloadFightDataTable Create(Aki.UniverseEditor.Interface.Fbs.Action.IPreloadFightDataTable? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPreloadFightDataTable
		{
			Instance = instance.Value
		};
	}
}
