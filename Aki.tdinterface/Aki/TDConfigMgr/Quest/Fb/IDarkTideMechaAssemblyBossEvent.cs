using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDarkTideMechaAssemblyBossEvent : IDarkTideBossEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideMechaAssemblyBossEvent Instance;

	public override EDarkTideBossEventType Type => (EDarkTideBossEventType)Instance.Type;

	public static IDarkTideMechaAssemblyBossEvent Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideMechaAssemblyBossEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideMechaAssemblyBossEvent
		{
			Instance = instance.Value
		};
	}
}
