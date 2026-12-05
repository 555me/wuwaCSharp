using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IKillSingleMonster
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IKillSingleMonster Instance;

	public virtual int EntityId => Instance.EntityId;

	public virtual int AddTime => Instance.AddTime;

	public static IKillSingleMonster Create(Aki.UniverseEditor.Interface.Fbs.Quest.IKillSingleMonster? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IKillSingleMonster
		{
			Instance = instance.Value
		};
	}
}
