using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterShowOnDeathConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterShowOnDeathConfig Instance;

	public virtual EMonsterShowOnDeathType Type => (EMonsterShowOnDeathType)Instance.Type;

	public static IMonsterShowOnDeathConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterShowOnDeathConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterShowOnDeathConfig
		{
			Instance = instance.Value
		};
	}
}
