using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterCommunicationGroupConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterCommunicationGroupConfig Instance;

	public virtual int GroupId => Instance.GroupId;

	public static IMonsterCommunicationGroupConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterCommunicationGroupConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterCommunicationGroupConfig
		{
			Instance = instance.Value
		};
	}
}
