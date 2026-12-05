using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMonsterNpcInteractConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMonsterNpcInteractConfigBase Instance;

	public virtual EMonsterNpcInteractType Type => (EMonsterNpcInteractType)Instance.Type;

	public static IMonsterNpcInteractConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IMonsterNpcInteractConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterNpcInteractConfigBase
		{
			Instance = instance.Value
		};
	}
}
