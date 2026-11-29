using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDarkTideModule
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideModule Instance;

	public virtual EDarkTideModuleType Type => (EDarkTideModuleType)Instance.Type;

	public static IDarkTideModule Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideModule? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideModule
		{
			Instance = instance.Value
		};
	}
}
