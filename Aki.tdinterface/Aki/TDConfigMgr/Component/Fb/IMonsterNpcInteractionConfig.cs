using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterNpcInteractionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterNpcInteractionConfig Instance;

	public virtual EMonsterNpcInteractionType Type => (EMonsterNpcInteractionType)Instance.Type;

	public static IMonsterNpcInteractionConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterNpcInteractionConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterNpcInteractionConfig
		{
			Instance = instance.Value
		};
	}
}
