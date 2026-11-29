using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ICheckTrapDefenseEventMonsterKilled : ICheckTrapDefenseEventBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ICheckTrapDefenseEventMonsterKilled Instance;

	public override ECheckTrapDefenseEvent Type => (ECheckTrapDefenseEvent)Instance.Type;

	public virtual int Id => Instance.Id;

	public static ICheckTrapDefenseEventMonsterKilled Create(Aki.UniverseEditor.Interface.Fbs.Quest.ICheckTrapDefenseEventMonsterKilled? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckTrapDefenseEventMonsterKilled
		{
			Instance = instance.Value
		};
	}
}
